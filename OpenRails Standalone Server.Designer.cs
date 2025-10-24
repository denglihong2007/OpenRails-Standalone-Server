namespace Server
{
    partial class Server
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            startButton = new System.Windows.Forms.Button();
            portLabel = new System.Windows.Forms.Label();
            portTextBox = new System.Windows.Forms.TextBox();
            disconnectButton = new System.Windows.Forms.Button();
            clientsDataGridView = new System.Windows.Forms.DataGridView();
            identifier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dc = new System.Windows.Forms.DataGridViewButtonColumn();
            label1 = new System.Windows.Forms.Label();
            DispatcherLabel = new System.Windows.Forms.Label();
            changeDispatcherButton = new System.Windows.Forms.Button();
            timer1 = new System.Windows.Forms.Timer(components);
            lblRoute = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)clientsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // startButton
            // 
            startButton.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            startButton.Location = new System.Drawing.Point(13, 75);
            startButton.Margin = new System.Windows.Forms.Padding(4);
            startButton.Name = "startButton";
            startButton.Size = new System.Drawing.Size(216, 28);
            startButton.TabIndex = 23;
            startButton.TabStop = false;
            startButton.Text = "启动服务器";
            startButton.UseVisualStyleBackColor = true;
            startButton.Click += StartButton_Click;
            // 
            // portLabel
            // 
            portLabel.AutoSize = true;
            portLabel.BackColor = System.Drawing.Color.Transparent;
            portLabel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            portLabel.Location = new System.Drawing.Point(17, 13);
            portLabel.Margin = new System.Windows.Forms.Padding(8, 4, 4, 4);
            portLabel.Name = "portLabel";
            portLabel.Size = new System.Drawing.Size(44, 17);
            portLabel.TabIndex = 22;
            portLabel.Text = "端口：";
            // 
            // portTextBox
            // 
            portTextBox.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            portTextBox.Location = new System.Drawing.Point(69, 10);
            portTextBox.Margin = new System.Windows.Forms.Padding(4);
            portTextBox.MaxLength = 10;
            portTextBox.Name = "portTextBox";
            portTextBox.Size = new System.Drawing.Size(160, 24);
            portTextBox.TabIndex = 20;
            portTextBox.TabStop = false;
            portTextBox.Text = "9000";
            portTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // disconnectButton
            // 
            disconnectButton.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            disconnectButton.Location = new System.Drawing.Point(127, 111);
            disconnectButton.Margin = new System.Windows.Forms.Padding(4);
            disconnectButton.Name = "disconnectButton";
            disconnectButton.Size = new System.Drawing.Size(102, 28);
            disconnectButton.TabIndex = 26;
            disconnectButton.TabStop = false;
            disconnectButton.Text = "移除所有人";
            disconnectButton.UseVisualStyleBackColor = true;
            disconnectButton.Click += DisconnectButton_Click;
            // 
            // clientsDataGridView
            // 
            clientsDataGridView.AllowUserToAddRows = false;
            clientsDataGridView.AllowUserToDeleteRows = false;
            clientsDataGridView.AllowUserToResizeColumns = false;
            clientsDataGridView.AllowUserToResizeRows = false;
            clientsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            clientsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            clientsDataGridView.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            clientsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            clientsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            clientsDataGridView.ColumnHeadersHeight = 24;
            clientsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            clientsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { identifier, name, dc });
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            clientsDataGridView.DefaultCellStyle = dataGridViewCellStyle12;
            clientsDataGridView.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            clientsDataGridView.EnableHeadersVisualStyles = false;
            clientsDataGridView.ImeMode = System.Windows.Forms.ImeMode.Off;
            clientsDataGridView.Location = new System.Drawing.Point(13, 147);
            clientsDataGridView.Margin = new System.Windows.Forms.Padding(4);
            clientsDataGridView.MultiSelect = false;
            clientsDataGridView.Name = "clientsDataGridView";
            clientsDataGridView.ReadOnly = true;
            clientsDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            clientsDataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle13;
            clientsDataGridView.RowHeadersVisible = false;
            clientsDataGridView.RowHeadersWidth = 40;
            clientsDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.Black;
            clientsDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle14;
            clientsDataGridView.RowTemplate.Height = 24;
            clientsDataGridView.RowTemplate.ReadOnly = true;
            clientsDataGridView.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            clientsDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            clientsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            clientsDataGridView.ShowCellErrors = false;
            clientsDataGridView.ShowCellToolTips = false;
            clientsDataGridView.ShowEditingIcon = false;
            clientsDataGridView.ShowRowErrors = false;
            clientsDataGridView.Size = new System.Drawing.Size(216, 241);
            clientsDataGridView.TabIndex = 30;
            clientsDataGridView.TabStop = false;
            clientsDataGridView.CellClick += ClientsDataGridView_CellClick;
            // 
            // identifier
            // 
            identifier.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            identifier.DefaultCellStyle = dataGridViewCellStyle9;
            identifier.HeaderText = "ID";
            identifier.MaxInputLength = 20;
            identifier.MinimumWidth = 20;
            identifier.Name = "identifier";
            identifier.ReadOnly = true;
            identifier.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            identifier.Width = 70;
            // 
            // name
            // 
            name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            name.DefaultCellStyle = dataGridViewCellStyle10;
            name.HeaderText = "名字";
            name.MaxInputLength = 20;
            name.MinimumWidth = 20;
            name.Name = "name";
            name.ReadOnly = true;
            name.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // dc
            // 
            dc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dc.DefaultCellStyle = dataGridViewCellStyle11;
            dc.HeaderText = "断开连接";
            dc.MinimumWidth = 20;
            dc.Name = "dc";
            dc.ReadOnly = true;
            dc.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            dc.Text = "滚出去";
            dc.UseColumnTextForButtonValue = true;
            dc.Width = 80;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            label1.Location = new System.Drawing.Point(17, 37);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(56, 17);
            label1.TabIndex = 32;
            label1.Text = "调度员：";
            // 
            // DispatcherLabel
            // 
            DispatcherLabel.AutoSize = true;
            DispatcherLabel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            DispatcherLabel.Location = new System.Drawing.Point(79, 37);
            DispatcherLabel.Name = "DispatcherLabel";
            DispatcherLabel.Size = new System.Drawing.Size(56, 17);
            DispatcherLabel.TabIndex = 33;
            DispatcherLabel.Text = "虚位以待";
            // 
            // changeDispatcherButton
            // 
            changeDispatcherButton.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            changeDispatcherButton.Location = new System.Drawing.Point(13, 111);
            changeDispatcherButton.Margin = new System.Windows.Forms.Padding(4);
            changeDispatcherButton.Name = "changeDispatcherButton";
            changeDispatcherButton.Size = new System.Drawing.Size(102, 28);
            changeDispatcherButton.TabIndex = 34;
            changeDispatcherButton.TabStop = false;
            changeDispatcherButton.Text = "更改调度";
            changeDispatcherButton.UseVisualStyleBackColor = true;
            changeDispatcherButton.Click += ChangeDispatcherButton_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
            // 
            // lblRoute
            // 
            lblRoute.AutoSize = true;
            lblRoute.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            lblRoute.Location = new System.Drawing.Point(79, 54);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new System.Drawing.Size(70, 17);
            lblRoute.TabIndex = 36;
            lblRoute.Text = "CHUANYU1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
            label3.Location = new System.Drawing.Point(17, 54);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(44, 17);
            label3.TabIndex = 35;
            label3.Text = "线路：";
            // 
            // Server
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(242, 401);
            Controls.Add(lblRoute);
            Controls.Add(label3);
            Controls.Add(changeDispatcherButton);
            Controls.Add(DispatcherLabel);
            Controls.Add(label1);
            Controls.Add(clientsDataGridView);
            Controls.Add(startButton);
            Controls.Add(portLabel);
            Controls.Add(portTextBox);
            Controls.Add(disconnectButton);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4);
            MaximizeBox = false;
            Name = "Server";
            ShowIcon = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "OR服务端";
            FormClosing += Server_FormClosing;
            ((System.ComponentModel.ISupportInitialize)clientsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label portLabel;
        private System.Windows.Forms.TextBox portTextBox;
        private System.Windows.Forms.Button disconnectButton;
        private System.Windows.Forms.DataGridView clientsDataGridView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label DispatcherLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn identifier;
        private System.Windows.Forms.DataGridViewTextBoxColumn name;
        private System.Windows.Forms.DataGridViewButtonColumn dc;
        private System.Windows.Forms.Button changeDispatcherButton;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblRoute;
        private System.Windows.Forms.Label label3;
    }
}

