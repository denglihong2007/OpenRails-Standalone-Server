using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace Server
{
    public partial class Server : Form
    {
        private bool Avtive = false;
        private string log;
        public string Route = string.Empty;
        public Dictionary<string, List<string>> PlayerTrains = [];
        public string Dispatcher
        {
            get
            {
                return dispatcher;
            }
            set
            {
                dispatcher = value;
                if (value != null)
                {
                    Log(SystemMsg("新的调度员是" + value));
                    DispatcherLabel.Text = value;
                    foreach (MyClient myClient in clients.Values)
                    {
                        if (myClient.username.ToString() == value)
                        {
                            Send("10: SERVER YOU", myClient);
                        }//对新调度说：看中你了
                        else
                        {
                            Send((7 + value.Length).ToString() + ": SERVER " + value, myClient);
                        }//对其它用户说：看中谁了
                    }
                }
                else
                {
                    DispatcherLabel.Text = "虚位以待";
                }
            }
        }
        private string dispatcher = null;
        private Thread listener = null;
        private long id = 0;
        private struct MyClient
        {
            public long id;
            public StringBuilder username;
            public TcpClient client;
            public NetworkStream stream;
            public byte[] buffer;
            public StringBuilder data;
            public EventWaitHandle handle;
        };
        private readonly ConcurrentDictionary<long, MyClient> clients = new();
        private Task send = null;
        private Thread disconnect = null;
        private bool exit = false;

        public Server()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
            timer1.Start();
        }

        private void Log(string msg = "") // clear the log if message is not supplied or is empty
        {
            if (!exit)
            {
                if (msg.Length > 0)
                {
                    log += string.Format("[ {0} ] {1}{2}", DateTime.Now.ToString("HH:mm"), msg, Environment.NewLine);
                }
                else
                {
                    log = "";
                }
            }
        }

        private static string ErrorMsg(string msg)
        {
            return string.Format("ERROR: {0}", msg);
        }

        private static string SystemMsg(string msg)
        {
            return string.Format("SYSTEM: {0}", msg);
        }

        private void Active(bool status)
        {
            if (!exit)
            {
                startButton.Invoke((MethodInvoker)delegate
                {
                    Avtive = status;
                    if (status)
                    {
                        portTextBox.Enabled = false;
                        startButton.Text = "Stop";
                        Log(SystemMsg("Server has started"));
                    }
                    else
                    {
                        portTextBox.Enabled = true;
                        startButton.Text = "Start";
                        Log(SystemMsg("Server has stopped"));
                    }
                });
            }
        }

        private void AddToGrid(long id, string name)
        {
            if (!exit)
            {
                clientsDataGridView.Invoke((MethodInvoker)delegate
                {
                    string[] row = [id.ToString(), name];
                    clientsDataGridView.Rows.Add(row);
                });
            }
        }

        private void RemoveFromGrid(long id)
        {
            if (!exit)
            {
                clientsDataGridView.Invoke((MethodInvoker)delegate
                {
                    foreach (DataGridViewRow row in clientsDataGridView.Rows)
                    {
                        if (row.Cells["identifier"].Value.ToString() == id.ToString())
                        {
                            clientsDataGridView.Rows.RemoveAt(row.Index);
                            break;
                        }
                    }
                });
            }
        }

        private void Read(IAsyncResult result)
        {
            MyClient obj = (MyClient)result.AsyncState;
            int bytes = 0;
            if (obj.client.Connected)
            {
                try
                {
                    bytes = obj.stream.EndRead(result);
                }
                catch (Exception ex)
                {
                    Log(ErrorMsg(ex.Message));
                }
            }
            if (bytes > 0)
            {
                obj.data.AppendFormat("{0}", Encoding.Unicode.GetString(obj.buffer, 0, bytes));
                try
                {
                    if (obj.stream.DataAvailable)
                    {
                        obj.stream.BeginRead(obj.buffer, 0, obj.buffer.Length, new AsyncCallback(Read), obj);
                    }
                    else
                    {

                        if (obj.data.ToString().Contains("CHANGESERVER"))
                        {
                            List<string> array = [.. obj.data.ToString().Split(' ')];
                            Dispatcher = array[array.IndexOf("CHANGESERVER") + 1];
                        }

                        string msg = string.Format("{0}: {1}", obj.username, obj.data);
                        Log(msg);
                        Send(obj.data.ToString(), obj.id);
                        obj.data.Clear();
                        obj.handle.Set();
                    }
                }
                catch (Exception ex)
                {
                    obj.data.Clear();
                    Log(ErrorMsg(ex.Message));
                    obj.handle.Set();
                }
            }
            else
            {
                obj.client.Close();
                obj.handle.Set();
            }
        }
        private void GetName(IAsyncResult result)
        {
            MyClient obj = (MyClient)result.AsyncState;
            int bytes = 0;
            if (obj.client.Connected)
            {
                try
                {
                    bytes = obj.stream.EndRead(result);
                }
                catch (Exception ex)
                {
                    Log(ErrorMsg(ex.Message));
                }
            }
            if (bytes > 0)
            {
                obj.data.Append(Encoding.Unicode.GetString(obj.buffer, 0, bytes));
                foreach (MyClient myClient in clients.Values)
                {
                    if (obj.data.ToString().Contains("CHELIANGCHECK"))
                    {
                        Send(obj.data.ToString(), myClient);
                    }
                    else if (myClient.username.ToString() == Dispatcher)
                    {
                        Send(obj.data.ToString(), myClient);
                    }
                }//发给调度员：新玩家加入
                try
                {
                    if (obj.stream.DataAvailable)
                    {
                        obj.stream.BeginRead(obj.buffer, 0, obj.buffer.Length, new AsyncCallback(GetName), obj);
                    }
                    else
                    {
                        Log(obj.data.ToString());
                        string keyword = "PLAYER";
                        int index = obj.data.ToString().IndexOf(keyword);
                        if (index != -1)
                        {
                            int startIndex = index + keyword.Length + 1;
                            int endIndex = obj.data.ToString().IndexOf(' ', startIndex);
                            if (endIndex == -1)
                            {
                                endIndex = obj.data.ToString().Length;
                            }
                            obj.username.Append(obj.data.ToString().AsSpan(startIndex, endIndex - startIndex));
                            string pattern = @"\""([^\""]+\.(eng|wag))\""";
                            MatchCollection matches = Regex.Matches(obj.data.ToString(), pattern);
                            List<string> Trains = [];
                            foreach (Match match in matches)
                            {
                                Trains.Add(match.Groups[1].Value);
                            }
                            PlayerTrains.Add(obj.username.ToString(), Trains);
                            if (Dispatcher == null)
                            {
                                Route = obj.data.ToString().Split("\n")[0].Split("\r")[3];
                            }
                        }
                        else
                        {
                            obj.username.Append("CIR " + obj.client.Client.RemoteEndPoint);
                        }

                        obj.data.Clear();
                        obj.handle.Set();
                    }
                }
                catch (Exception ex)
                {
                    obj.data.Clear();
                    Log(ErrorMsg(ex.Message));
                    obj.handle.Set();
                }
            }
            else
            {
                obj.client.Close();
                obj.handle.Set();
            }
        }
        private void Connection(MyClient obj)
        {
            obj.stream.BeginRead(obj.buffer, 0, obj.buffer.Length, new AsyncCallback(GetName), obj);
            obj.handle.WaitOne();
            clients.TryAdd(obj.id, obj);
            if (!obj.username.ToString().StartsWith("CIR"))
            {
                Dispatcher ??= obj.username.ToString();
            }
            AddToGrid(obj.id, obj.username.ToString());
            string msg = string.Format("{0} has connected", obj.username);
            Log(SystemMsg(msg));
            while (obj.client.Connected)
            {
                try
                {
                    obj.stream.BeginRead(obj.buffer, 0, obj.buffer.Length, new AsyncCallback(Read), obj);
                    obj.handle.WaitOne();
                }
                catch (Exception ex)
                {
                    Log(ErrorMsg(ex.Message));
                }
            }
            obj.client.Close();
            clients.TryRemove(obj.id, out MyClient tmp);
            RemoveFromGrid(tmp.id);
            Log(SystemMsg(tmp.username.ToString() + "退出"));
            Send((5 + tmp.username.ToString().Length).ToString() + ": LOST " + tmp.username.ToString(), obj.id);
            if (!tmp.username.ToString().Contains("CIR"))
            {
                PlayerTrains.Remove(tmp.username.ToString());
            }
            if (tmp.username.ToString() == Dispatcher)
            {
                Send((5 + tmp.username.ToString().Length).ToString() + ": QUIT " + tmp.username.ToString(), obj.id);
                msg = "21: SERVER WhoCanBeServer";
                Log(SystemMsg("寻找新的调度员"));
                Send(msg, tmp.id);
                foreach (var client in clients)
                {
                    if (client.Value.id != tmp.id && client.Value.username.ToString().Length < 6)
                    {
                        Dispatcher = client.Value.username.ToString();
                        break;
                    }
                }
                if (tmp.username.ToString() == Dispatcher)
                {
                    Dispatcher = null;
                    if (clients.Count == 0)
                    {
                        Route = String.Empty;
                    }
                }
            }
        }

        private async void Listener(IPAddress ip, int port)
        {
            TcpListener listener = null;
            try
            {
                listener = new TcpListener(ip, port);
                listener.Start();
                Active(true);
                while (Avtive)
                {
                    if (listener.Pending())
                    {
                        try
                        {
                            MyClient obj = new()
                            {
                                id = id,
                                username = new StringBuilder(),
                                client = listener.AcceptTcpClient()
                            };
                            obj.stream = obj.client.GetStream();
                            obj.buffer = new byte[obj.client.ReceiveBufferSize];
                            obj.data = new StringBuilder();
                            obj.handle = new EventWaitHandle(false, EventResetMode.AutoReset);
                            Thread th = new(() => Connection(obj))
                            {
                                IsBackground = true
                            };
                            th.Start();
                            id++;
                        }
                        catch (Exception ex)
                        {
                            Log(ErrorMsg(ex.Message));
                        }
                    }
                    else
                    {
                        await Task.Delay(500);
                    }
                }
                Active(false);
            }
            catch (Exception ex)
            {
                Log(ErrorMsg(ex.Message));
            }
            finally
            {
                listener?.Server.Close();
            }
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (Avtive)
            {
                Avtive = false;
            }
            else if (listener == null || !listener.IsAlive)
            {
                string number = portTextBox.Text.Trim();
                bool error = false;
                IPAddress ip = null;
                try
                {
                    ip = IPAddress.Parse("0.0.0.0");
                }
                catch
                {
                    error = true;
                    Log(SystemMsg("Address is not valid"));
                }
                int port = -1;
                if (number.Length < 1)
                {
                    error = true;
                    Log(SystemMsg("Port number is required"));
                }
                else if (!int.TryParse(number, out port))
                {
                    error = true;
                    Log(SystemMsg("Port number is not valid"));
                }
                else if (port < 0 || port > 65535)
                {
                    error = true;
                    Log(SystemMsg("Port number is out of range"));
                }
                if (!error)
                {
                    listener = new Thread(() => Listener(ip, port))
                    {
                        IsBackground = true
                    };
                    listener.Start();
                }
            }
        }

        private void Write(IAsyncResult result)
        {
            MyClient obj = (MyClient)result.AsyncState;
            if (obj.client.Connected)
            {
                try
                {
                    obj.stream.EndWrite(result);
                }
                catch (Exception ex)
                {
                    Log(ErrorMsg(ex.Message));
                }
            }
        }

        private void BeginWrite(string msg, MyClient obj) // send the message to a specific client
        {
            byte[] buffer = Encoding.Unicode.GetBytes(msg);
            if (obj.client.Connected)
            {
                try
                {
                    obj.stream.BeginWrite(buffer, 0, buffer.Length, new AsyncCallback(Write), obj);
                }
                catch (Exception ex)
                {
                    Log(ErrorMsg(ex.Message));
                }
            }
        }

        private void BeginWrite(string msg, long id = -1) // send the message to everyone except the sender or set ID to lesser than zero to send to everyone
        {
            byte[] buffer = Encoding.Unicode.GetBytes(msg);
            foreach (KeyValuePair<long, MyClient> obj in clients)
            {
                if (id != obj.Value.id && obj.Value.client.Connected)
                {
                    try
                    {
                        obj.Value.stream.BeginWrite(buffer, 0, buffer.Length, new AsyncCallback(Write), obj.Value);
                    }
                    catch (Exception ex)
                    {
                        Log(ErrorMsg(ex.Message));
                    }
                }
            }
        }

        private void Send(string msg, MyClient obj)
        {
            if (send == null || send.IsCompleted)
            {
                send = Task.Factory.StartNew(() => BeginWrite(msg, obj));
            }
            else
            {
                send.ContinueWith(antecendent => BeginWrite(msg, obj));
            }
        }

        private void Send(string msg, long id = -1)
        {
            if (send == null || send.IsCompleted)
            {
                send = Task.Factory.StartNew(() => BeginWrite(msg, id));
            }
            else
            {
                send.ContinueWith(antecendent => BeginWrite(msg, id));
            }
        }

        private void Disconnect(long id = -1) // disconnect everyone if ID is not supplied or is lesser than zero
        {
            if (disconnect == null || !disconnect.IsAlive)
            {
                disconnect = new Thread(() =>
                {
                    if (id >= 0)
                    {
                        clients.TryGetValue(id, out MyClient obj);
                        obj.client.Close();
                        RemoveFromGrid(obj.id);
                    }
                    else
                    {
                        foreach (KeyValuePair<long, MyClient> obj in clients)
                        {
                            obj.Value.client.Close();
                            RemoveFromGrid(obj.Value.id);
                        }
                    }
                })
                {
                    IsBackground = true
                };
                disconnect.Start();
            }
        }

        private void DisconnectButton_Click(object sender, EventArgs e)
        {
            Disconnect();
        }

        private void Server_FormClosing(object sender, FormClosingEventArgs e)
        {
            exit = true;
            Avtive = false;
            Disconnect();
        }

        private void ClientsDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == clientsDataGridView.Columns["dc"].Index)
            {
                long.TryParse(clientsDataGridView.Rows[e.RowIndex].Cells["identifier"].Value.ToString(), out long id);
                Disconnect(id);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            Log();
        }

        private void ChangeDispatcherButton_Click(object sender, EventArgs e)
        {
            if (clientsDataGridView.SelectedRows != null)
            {
                if (clientsDataGridView.SelectedRows.Count == 1)
                {
                    string Name = clientsDataGridView.SelectedRows[0].Cells["name"].Value.ToString();
                    if (!Name.StartsWith("CIR"))
                    {
                        Dispatcher = Name;
                    }
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Avtive)
            {
                lblRoute.Text = Route;
                string filePath = portTextBox.Text + "端口日志.txt";
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                using StreamWriter writer = File.CreateText(filePath);
                writer.Write(log);
                try
                {
                    string Players = "";
                    foreach(DataGridViewRow i in clientsDataGridView.Rows)
                    {
                        Players += i.Cells[1].Value.ToString() + " ";
                    }
                }
                catch
                {
                }
            }
        }
    }
}
