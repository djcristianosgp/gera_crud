namespace gera_crud
{
    partial class FrmGeradorEstruturas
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
            gbDadosConextions = new GroupBox();
            btnTestarConexao = new Button();
            txtDatabase = new TextBox();
            label5 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtUser = new TextBox();
            label3 = new Label();
            txtPort = new TextBox();
            label2 = new Label();
            txtHost = new TextBox();
            label1 = new Label();
            btnIniciar = new Button();
            txtLogs = new RichTextBox();
            pbProgresso = new ProgressBar();
            gbDadosConextions.SuspendLayout();
            SuspendLayout();
            // 
            // gbDadosConextions
            // 
            gbDadosConextions.Controls.Add(btnTestarConexao);
            gbDadosConextions.Controls.Add(txtDatabase);
            gbDadosConextions.Controls.Add(label5);
            gbDadosConextions.Controls.Add(txtPassword);
            gbDadosConextions.Controls.Add(label4);
            gbDadosConextions.Controls.Add(txtUser);
            gbDadosConextions.Controls.Add(label3);
            gbDadosConextions.Controls.Add(txtPort);
            gbDadosConextions.Controls.Add(label2);
            gbDadosConextions.Controls.Add(txtHost);
            gbDadosConextions.Controls.Add(label1);
            gbDadosConextions.Dock = DockStyle.Left;
            gbDadosConextions.Location = new Point(0, 0);
            gbDadosConextions.Name = "gbDadosConextions";
            gbDadosConextions.Size = new Size(236, 450);
            gbDadosConextions.TabIndex = 0;
            gbDadosConextions.TabStop = false;
            gbDadosConextions.Text = "groupBox1";
            // 
            // btnTestarConexao
            // 
            btnTestarConexao.Dock = DockStyle.Bottom;
            btnTestarConexao.Location = new Point(3, 409);
            btnTestarConexao.Name = "btnTestarConexao";
            btnTestarConexao.Size = new Size(230, 38);
            btnTestarConexao.TabIndex = 10;
            btnTestarConexao.Text = "Testar Conexão";
            btnTestarConexao.UseVisualStyleBackColor = true;
            btnTestarConexao.Click += btnTestarConexao_Click;
            // 
            // txtDatabase
            // 
            txtDatabase.Dock = DockStyle.Top;
            txtDatabase.Location = new Point(3, 221);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(230, 23);
            txtDatabase.TabIndex = 9;
            txtDatabase.Text = "bdteste";
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Location = new Point(3, 199);
            label5.Name = "label5";
            label5.Size = new Size(230, 22);
            label5.TabIndex = 8;
            label5.Text = "DataBase";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Top;
            txtPassword.Location = new Point(3, 176);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(230, 23);
            txtPassword.TabIndex = 7;
            txtPassword.Text = "1234";
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Location = new Point(3, 154);
            label4.Name = "label4";
            label4.Size = new Size(230, 22);
            label4.TabIndex = 6;
            label4.Text = "Password";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUser
            // 
            txtUser.Dock = DockStyle.Top;
            txtUser.Location = new Point(3, 131);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(230, 23);
            txtUser.TabIndex = 5;
            txtUser.Text = "postgres";
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(3, 109);
            label3.Name = "label3";
            label3.Size = new Size(230, 22);
            label3.TabIndex = 4;
            label3.Text = "User";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPort
            // 
            txtPort.Dock = DockStyle.Top;
            txtPort.Location = new Point(3, 86);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(230, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "5440";
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Location = new Point(3, 64);
            label2.Name = "label2";
            label2.Size = new Size(230, 22);
            label2.TabIndex = 2;
            label2.Text = "Port";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtHost
            // 
            txtHost.Dock = DockStyle.Top;
            txtHost.Location = new Point(3, 41);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(230, 23);
            txtHost.TabIndex = 1;
            txtHost.Text = "localhost";
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Location = new Point(3, 19);
            label1.Name = "label1";
            label1.Size = new Size(230, 22);
            label1.TabIndex = 0;
            label1.Text = "Host";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnIniciar
            // 
            btnIniciar.Dock = DockStyle.Bottom;
            btnIniciar.Enabled = false;
            btnIniciar.Location = new Point(236, 412);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(385, 38);
            btnIniciar.TabIndex = 11;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // txtLogs
            // 
            txtLogs.Dock = DockStyle.Fill;
            txtLogs.Location = new Point(236, 0);
            txtLogs.Name = "txtLogs";
            txtLogs.Size = new Size(385, 389);
            txtLogs.TabIndex = 12;
            txtLogs.Text = "";
            // 
            // pbProgresso
            // 
            pbProgresso.Dock = DockStyle.Bottom;
            pbProgresso.Location = new Point(236, 389);
            pbProgresso.Name = "pbProgresso";
            pbProgresso.Size = new Size(385, 23);
            pbProgresso.TabIndex = 13;
            // 
            // FrmGeradorEstruturas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 450);
            Controls.Add(txtLogs);
            Controls.Add(pbProgresso);
            Controls.Add(btnIniciar);
            Controls.Add(gbDadosConextions);
            Name = "FrmGeradorEstruturas";
            Text = "FrmGeradorEstruturas";
            gbDadosConextions.ResumeLayout(false);
            gbDadosConextions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbDadosConextions;
        private TextBox txtHost;
        private Label label1;
        private TextBox txtDatabase;
        private Label label5;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtUser;
        private Label label3;
        private TextBox txtPort;
        private Label label2;
        private Button btnTestarConexao;
        private Button btnIniciar;
        private RichTextBox txtLogs;
        private ProgressBar pbProgresso;
    }
}