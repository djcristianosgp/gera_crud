using Npgsql;

namespace gera_crud
{
    public partial class FrmGeradorEstruturas : Form
    {
        public FrmGeradorEstruturas()
        {
            InitializeComponent();
        }

        private string coon = string.Empty;

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            if (await GeraConn())
            {
                txtLogs.Clear();
                pbProgresso.Value = 0;

                var gerador = new PostgresClassGenerator(coon);

                // Vincula eventos
                gerador.OnLog += msg =>
                {
                    if (txtLogs.InvokeRequired)
                        txtLogs.Invoke(new Action(() => txtLogs.AppendText(msg + Environment.NewLine)));
                    else
                        txtLogs.AppendText(msg + Environment.NewLine);
                };

                gerador.OnProgress += (atual, total) =>
                {
                    if (pbProgresso.InvokeRequired)
                        pbProgresso.Invoke(new Action(() =>
                        {
                            pbProgresso.Maximum = total;
                            pbProgresso.Value = atual;
                        }));
                    else
                    {
                        pbProgresso.Maximum = total;
                        pbProgresso.Value = atual;
                    }
                };

                // Executa em thread separada para não travar a UI
                await Task.Run(() => gerador.Executar());

                MessageBox.Show("✅ Processo concluído com sucesso!", "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public async Task<bool> GeraConn()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHost.Text) ||
                    string.IsNullOrWhiteSpace(txtPort.Text) ||
                    string.IsNullOrWhiteSpace(txtUser.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtDatabase.Text))
                {
                    MessageBox.Show("Todos os campos precisam estar preenchidos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string connString = string.Format(
                    "Host={0};Port={1};Username={2};Password={3};Database={4};",
                    txtHost.Text.Trim(),
                    txtPort.Text.Trim(),
                    txtUser.Text.Trim(),
                    txtPassword.Text.Trim(),
                    txtDatabase.Text.Trim()
                );

                using var conn = new NpgsqlConnection(connString);
                await conn.OpenAsync(); // tenta abrir
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    coon = connString;
                    conn.Close();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private async void btnTestarConexao_Click(object sender, EventArgs e)
        {
            btnTestarConexao.Enabled = false;
            btnTestarConexao.Text = "Testando...";
            try
            {
                if (await GeraConn())
                {
                    MessageBox.Show("✅ Conectado com sucesso!", "Conexão OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnIniciar.Enabled = true;
                }
                else
                {
                    MessageBox.Show("❌ Não foi possível conectar ao banco.", "Falha", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                btnTestarConexao.Enabled = true;
                btnTestarConexao.Text = "Testar Conexão";
            }
        }
    }
}
