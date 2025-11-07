using Npgsql;
using System.Text;

namespace gera_crud
{
    public class PostgresClassGenerator
    {
        private readonly string _connectionString;

        // 🔔 Eventos de log e progresso
        public event Action<string>? OnLog;
        public event Action<int, int>? OnProgress; // progressoAtual, progressoTotal

        public PostgresClassGenerator(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Executar()
        {
            Log("🔍 Lendo tabelas do banco de dados...");
            var tabelas = ObterTabelas();

            if (tabelas.Count == 0)
            {
                Log("⚠️ Nenhuma tabela encontrada no schema 'public'.");
                return;
            }

            Log($"Encontradas {tabelas.Count} tabelas.");

            int total = tabelas.Count;
            int atual = 0;

            foreach (var tabela in tabelas)
            {
                atual++;
                Log($"\n➡️ Gerando estrutura para tabela: {tabela}");
                OnProgress?.Invoke(atual, total);

                try
                {
                    var colunas = ObterColunas(tabela);
                    GerarModel(tabela, colunas);
                    GerarInterface(tabela);
                    GerarRepository(tabela, colunas);
                    GerarController(tabela);
                    Log($"✅ Estrutura da tabela '{tabela}' gerada com sucesso.");
                }
                catch (Exception ex)
                {
                    Log($"❌ Erro ao gerar estrutura da tabela '{tabela}': {ex.Message}");
                }
            }

            OnProgress?.Invoke(total, total);
            Log("\n✅ Geração concluída com sucesso!");
        }

        // ===============================================================
        // Métodos auxiliares (inalterados, apenas removido Console.WriteLine)
        // ===============================================================

        private List<string> ObterTabelas()
        {
            var tabelas = new List<string>();
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            var cmd = new NpgsqlCommand(@"
                SELECT table_name 
                FROM information_schema.tables 
                WHERE table_schema = 'public'
                ORDER BY table_name;", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                tabelas.Add(reader.GetString(0));

            return tabelas;
        }

        private List<(string Nome, string Tipo, bool Nulo, bool PK)> ObterColunas(string tabela)
        {
            var colunas = new List<(string, string, bool, bool)>();
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            var cmd = new NpgsqlCommand($@"
                SELECT 
                    c.column_name, 
                    c.data_type, 
                    c.is_nullable,
                    (SELECT EXISTS (
                        SELECT 1 FROM information_schema.table_constraints tc
                        JOIN information_schema.key_column_usage kcu
                        ON tc.constraint_name = kcu.constraint_name
                        WHERE tc.table_name = c.table_name AND kcu.column_name = c.column_name AND tc.constraint_type = 'PRIMARY KEY'
                    )) AS is_primary_key
                FROM information_schema.columns c
                WHERE table_schema = 'public' AND table_name = @tabela;", conn);

            cmd.Parameters.AddWithValue("tabela", tabela);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                colunas.Add((
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetString(2) == "YES",
                    reader.GetBoolean(3)
                ));
            }

            return colunas;
        }

        private void GerarModel(string tabela, List<(string Nome, string Tipo, bool Nulo, bool PK)> colunas)
        {
            var className = PascalCase(tabela);
            Log($"🧩 Gerando Model: {className}.cs");

            var sb = new StringBuilder();
            sb.AppendLine("using System;");
            sb.AppendLine("using System.ComponentModel.DataAnnotations;");
            sb.AppendLine("using System.ComponentModel.DataAnnotations.Schema;");
            sb.AppendLine();
            sb.AppendLine("namespace Models");
            sb.AppendLine("{");
            sb.AppendLine($"\t[Table(\"{tabela}\")]");
            sb.AppendLine($"\tpublic class {className}");
            sb.AppendLine("\t{");

            foreach (var c in colunas)
            {
                if (c.PK) sb.AppendLine("\t\t[Key]");
                sb.AppendLine($"\t\t[Column(\"{c.Nome}\")]");
                sb.AppendLine($"\t\tpublic {ConverterTipo(c.Tipo, c.Nulo)} {PascalCase(c.Nome)} {{ get; set; }}");
                sb.AppendLine();
            }

            sb.AppendLine("\t}");
            sb.AppendLine("}");

            SalvarArquivo($"Output/Models/{className}.cs", sb.ToString());
        }

        private void GerarInterface(string tabela)
        {
            var className = PascalCase(tabela);
            Log($"📘 Gerando Interface: I{className}Repository.cs");

            var sb = new StringBuilder();
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using Models;");
            sb.AppendLine();
            sb.AppendLine("namespace Interfaces");
            sb.AppendLine("{");
            sb.AppendLine($"\tpublic interface I{className}Repository");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tList<{className}> GetAll();");
            sb.AppendLine($"\t\t{className}? GetById(int id);");
            sb.AppendLine($"\t\tvoid Add({className} entity);");
            sb.AppendLine($"\t\tvoid Update({className} entity);");
            sb.AppendLine($"\t\tvoid Delete(int id);");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            SalvarArquivo($"Output/Interfaces/I{className}Repository.cs", sb.ToString());
        }

        private void GerarRepository(string tabela, List<(string Nome, string Tipo, bool Nulo, bool PK)> colunas)
        {
            var className = PascalCase(tabela);
            Log($"💾 Gerando Repository: {className}Repository.cs");

            var pk = colunas.FirstOrDefault(c => c.PK).Nome ?? "id";

            var sb = new StringBuilder();
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using Models;");
            sb.AppendLine("using Interfaces;");
            sb.AppendLine();
            sb.AppendLine("namespace Repositories");
            sb.AppendLine("{");
            sb.AppendLine($"\tpublic class {className}Repository : I{className}Repository");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tprivate readonly List<{className}> _db = new(); // Simulação");
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic List<{className}> GetAll() => _db;");
            sb.AppendLine($"\t\tpublic {className}? GetById(int id) => _db.Find(x => x.{PascalCase(pk)} == id);");
            sb.AppendLine($"\t\tpublic void Add({className} entity) => _db.Add(entity);");
            sb.AppendLine($"\t\tpublic void Update({className} entity) {{ /* atualização */ }}");
            sb.AppendLine($"\t\tpublic void Delete(int id) => _db.RemoveAll(x => x.{PascalCase(pk)} == id);");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            SalvarArquivo($"Output/Repositories/{className}Repository.cs", sb.ToString());
        }

        private void GerarController(string tabela)
        {
            var className = PascalCase(tabela);
            Log($"🧭 Gerando Controller: {className}Controller.cs");

            var sb = new StringBuilder();
            sb.AppendLine("using Microsoft.AspNetCore.Mvc;");
            sb.AppendLine("using Models;");
            sb.AppendLine("using Interfaces;");
            sb.AppendLine();
            sb.AppendLine("namespace Controllers");
            sb.AppendLine("{");
            sb.AppendLine("\t[ApiController]");
            sb.AppendLine("\t[Route(\"api/[controller]\")]");
            sb.AppendLine($"\tpublic class {className}Controller : ControllerBase");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tprivate readonly I{className}Repository _repo;");
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {className}Controller(I{className}Repository repo) => _repo = repo;");
            sb.AppendLine();
            sb.AppendLine("\t\t[HttpGet]");
            sb.AppendLine($"\t\tpublic IActionResult GetAll() => Ok(_repo.GetAll());");
            sb.AppendLine();
            sb.AppendLine("\t\t[HttpGet(\"{id}\")]");
            sb.AppendLine($"\t\tpublic IActionResult GetById(int id) => Ok(_repo.GetById(id));");
            sb.AppendLine();
            sb.AppendLine("\t\t[HttpPost]");
            sb.AppendLine($"\t\tpublic IActionResult Add([FromBody] {className} entity) {{ _repo.Add(entity); return Ok(); }}");
            sb.AppendLine();
            sb.AppendLine("\t\t[HttpPut]");
            sb.AppendLine($"\t\tpublic IActionResult Update([FromBody] {className} entity) {{ _repo.Update(entity); return Ok(); }}");
            sb.AppendLine();
            sb.AppendLine("\t\t[HttpDelete(\"{id}\")]");
            sb.AppendLine($"\t\tpublic IActionResult Delete(int id) {{ _repo.Delete(id); return Ok(); }}");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            SalvarArquivo($"Output/Controllers/{className}Controller.cs", sb.ToString());
        }

        // ===============================================================
        // Helpers
        // ===============================================================

        private void Log(string mensagem)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {mensagem}");
        }

        private static void SalvarArquivo(string caminho, string conteudo)
        {
            var dir = Path.GetDirectoryName(caminho);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
            File.WriteAllText(caminho, conteudo, Encoding.UTF8);
        }

        private static string ConverterTipo(string tipo, bool nulo)
        {
            string csTipo = tipo switch
            {
                "integer" => "int",
                "bigint" => "long",
                "smallint" => "short",
                "text" => "string",
                "character varying" => "string",
                "timestamp without time zone" => "DateTime",
                "timestamp with time zone" => "DateTimeOffset",
                "boolean" => "bool",
                "numeric" => "decimal",
                _ => "string"
            };

            return nulo && csTipo != "string" ? $"{csTipo}?" : csTipo;
        }

        private static string PascalCase(string texto)
        {
            return string.Join("", texto.Split('_', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => char.ToUpper(x[0]) + x.Substring(1).ToLower()));
        }
    }
}
