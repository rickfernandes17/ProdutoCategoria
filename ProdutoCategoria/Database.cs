using Microsoft.Data.Sqlite;

namespace ProdutoCategoria
{
    public static class Database
    {
        public static string CaminhoArquivo { get; } =
            Path.Combine(AppContext.BaseDirectory, "produtocategoria.db");

        private static string ConnectionString => $"Data Source={CaminhoArquivo}";

        private static SqliteConnection Abrir()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();

            return conn;
        }

        public static void Inicializar()
        {
            using var conn = Abrir();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Categoria (
    Id    INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome  TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Atributo (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoriaId  INTEGER NOT NULL,
    Nome         TEXT NOT NULL,
    Tipo         TEXT NOT NULL DEFAULT 'texto',
    Obrigatorio  INTEGER NOT NULL DEFAULT 0,
    Ordem        INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CategoriaId) REFERENCES Categoria (Id) ON DELETE CASCADE,
    UNIQUE (CategoriaId, Nome)
);

CREATE TABLE IF NOT EXISTS AtributoOpcao (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    AtributoId  INTEGER NOT NULL,
    Valor       TEXT NOT NULL,
    FOREIGN KEY (AtributoId) REFERENCES Atributo (Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Produto (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome         TEXT NOT NULL,
    CategoriaId  INTEGER NOT NULL,
    FOREIGN KEY (CategoriaId) REFERENCES Categoria (Id)
);

CREATE TABLE IF NOT EXISTS ProdutoAtributo (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    ProdutoId   INTEGER NOT NULL,
    AtributoId  INTEGER NOT NULL,
    Valor       TEXT NOT NULL,
    FOREIGN KEY (ProdutoId) REFERENCES Produto (Id) ON DELETE CASCADE,
    FOREIGN KEY (AtributoId) REFERENCES Atributo (Id) ON DELETE CASCADE,
    UNIQUE (ProdutoId, AtributoId)
);";
                cmd.ExecuteNonQuery();
            }

            GarantirColunaOrdem(conn);
            PopularDadosIniciais(conn);
        }

        private static void GarantirColunaOrdem(SqliteConnection conn)
        {
            bool existe;
            using (var check = conn.CreateCommand())
            {
                check.CommandText = "PRAGMA table_info(Atributo);";
                using var reader = check.ExecuteReader();
                existe = false;
                while (reader.Read())
                {
                    if (string.Equals(reader.GetString(1), "Ordem", StringComparison.OrdinalIgnoreCase))
                    {
                        existe = true;
                        break;
                    }
                }
            }

            if (existe)
                return;

            using var alter = conn.CreateCommand();
            alter.CommandText = "ALTER TABLE Atributo ADD COLUMN Ordem INTEGER NOT NULL DEFAULT 0;";
            alter.ExecuteNonQuery();
        }

        private static void PopularDadosIniciais(SqliteConnection conn)
        {
            using (var check = conn.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM Categoria;";
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    return;
            }

            using var tx = conn.BeginTransaction();

            var computador = AddCategoria(conn, tx, "Computador");
            var processador = AddAtributo(conn, tx, computador, "Processador", "lista", true, 1);
            AddOpcao(conn, tx, processador, "Ryzen 5");
            AddOpcao(conn, tx, processador, "Ryzen 7");
            AddOpcao(conn, tx, processador, "Intel Core i5");
            AddAtributo(conn, tx, computador, "Memória RAM (GB)", "numero", true, 2);
            AddAtributo(conn, tx, computador, "SSD (GB)", "numero", false, 3);

            var nobreak = AddCategoria(conn, tx, "Nobreak");
            AddAtributo(conn, tx, nobreak, "Potência (VA)", "numero", true, 1);
            AddAtributo(conn, tx, nobreak, "Autonomia (min)", "numero", false, 2);

            var cabo = AddCategoria(conn, tx, "Cabo de Rede");
            var categoriaCabo = AddAtributo(conn, tx, cabo, "Categoria do cabo", "lista", true, 1);
            AddOpcao(conn, tx, categoriaCabo, "Cat5e");
            AddOpcao(conn, tx, categoriaCabo, "Cat6");
            AddOpcao(conn, tx, categoriaCabo, "Cat6a");
            AddAtributo(conn, tx, cabo, "Comprimento (m)", "numero", true, 2);

            tx.Commit();
        }

        private static long AddCategoria(SqliteConnection conn, SqliteTransaction tx, string nome)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "INSERT INTO Categoria (Nome) VALUES ($nome) RETURNING Id;";
            cmd.Parameters.AddWithValue("$nome", nome);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        private static long AddAtributo(SqliteConnection conn, SqliteTransaction tx,
                                        long categoriaId, string nome, string tipo,
                                        bool obrigatorio, int ordem)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO Atributo (CategoriaId, Nome, Tipo, Obrigatorio, Ordem)
VALUES ($cat, $nome, $tipo, $obrig, $ordem) RETURNING Id;";
            cmd.Parameters.AddWithValue("$cat", categoriaId);
            cmd.Parameters.AddWithValue("$nome", nome);
            cmd.Parameters.AddWithValue("$tipo", tipo);
            cmd.Parameters.AddWithValue("$obrig", obrigatorio ? 1 : 0);
            cmd.Parameters.AddWithValue("$ordem", ordem);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        private static void AddOpcao(SqliteConnection conn, SqliteTransaction tx,
                                     long atributoId, string valor)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "INSERT INTO AtributoOpcao (AtributoId, Valor) VALUES ($id, $valor);";
            cmd.Parameters.AddWithValue("$id", atributoId);
            cmd.Parameters.AddWithValue("$valor", valor);
            cmd.ExecuteNonQuery();
        }

        public static List<Categoria> GetCategorias()
        {
            using var conn = Abrir();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Nome FROM Categoria ORDER BY Nome;";

            using var reader = cmd.ExecuteReader();
            var lista = new List<Categoria>();
            while (reader.Read())
            {
                lista.Add(new Categoria
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1)
                });
            }
            return lista;
        }

        public static List<Atributo> 
            GetAtributos(int categoriaId)
        {
            using var conn = Abrir();

            var atributos = new List<Atributo>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT Id, CategoriaId, Nome, Tipo, Obrigatorio, Ordem
FROM Atributo
WHERE CategoriaId = $cat
ORDER BY Ordem, Id;";
                cmd.Parameters.AddWithValue("$cat", categoriaId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    atributos.Add(new Atributo
                    {
                        Id = reader.GetInt32(0),
                        CategoriaId = reader.GetInt32(1),
                        Nome = reader.GetString(2),
                        Tipo = reader.GetString(3),
                        Obrigatorio = reader.GetInt32(4) == 1,
                        Ordem = reader.GetInt32(5)
                    });
                }
            }

            foreach (var atributo in atributos)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Valor FROM AtributoOpcao WHERE AtributoId = $id ORDER BY Id;";
                cmd.Parameters.AddWithValue("$id", atributo.Id);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    atributo.Opcoes.Add(reader.GetString(0));
            }

            return atributos;
        }

        public static int SalvarProduto(string nome, int categoriaId, Dictionary<int, string> valores)
        {
            using var conn = Abrir();
            using var tx = conn.BeginTransaction();

            int produtoId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
INSERT INTO Produto (Nome, CategoriaId)
VALUES ($nome, $cat) RETURNING Id;";
                cmd.Parameters.AddWithValue("$nome", nome);
                cmd.Parameters.AddWithValue("$cat", categoriaId);
                produtoId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var par in valores)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
INSERT INTO ProdutoAtributo (ProdutoId, AtributoId, Valor)
VALUES ($produto, $atributo, $valor);";
                cmd.Parameters.AddWithValue("$produto", produtoId);
                cmd.Parameters.AddWithValue("$atributo", par.Key);
                cmd.Parameters.AddWithValue("$valor", par.Value);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return produtoId;
        }

        public static List<Produto> GetProdutos()
        {
            using var conn = Abrir();

            var produtos = new List<Produto>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT p.Id, p.Nome, p.CategoriaId, c.Nome
FROM Produto p
JOIN Categoria c ON c.Id = p.CategoriaId
ORDER BY p.Id DESC;";

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    produtos.Add(new Produto
                    {
                        Id = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        CategoriaId = reader.GetInt32(2),
                        CategoriaNome = reader.GetString(3)
                    });
                }
            }

            foreach (var produto in produtos)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT a.Nome, pa.Valor
FROM ProdutoAtributo pa
JOIN Atributo a ON a.Id = pa.AtributoId
WHERE pa.ProdutoId = $id
ORDER BY a.Ordem, a.Id;";
                cmd.Parameters.AddWithValue("$id", produto.Id);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    produto.Valores[reader.GetString(0)] = reader.GetString(1);
            }

            return produtos;
        }

        public static int CriarCategoria(string nome)
        {
            using var conn = Abrir();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Categoria (Nome) VALUES ($nome) RETURNING Id;";
            cmd.Parameters.AddWithValue("$nome", nome.Trim());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static int CriarAtributo(int categoriaId, string nome, string tipo,
                                        bool obrigatorio, IEnumerable<string> opcoes)
        {
            using var conn = Abrir();
            using var tx = conn.BeginTransaction();

            int atributoId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
INSERT INTO Atributo (CategoriaId, Nome, Tipo, Obrigatorio, Ordem)
VALUES ($cat, $nome, $tipo, $obrig, $ordem) RETURNING Id;";
                cmd.Parameters.AddWithValue("$cat", categoriaId);
                cmd.Parameters.AddWithValue("$nome", nome.Trim());
                cmd.Parameters.AddWithValue("$tipo", tipo);
                cmd.Parameters.AddWithValue("$obrig", obrigatorio ? 1 : 0);
                cmd.Parameters.AddWithValue("$ordem", ProximaOrdem(conn, tx, categoriaId));
                atributoId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var opcao in opcoes)
            {
                if (string.IsNullOrWhiteSpace(opcao))
                    continue;

                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "INSERT INTO AtributoOpcao (AtributoId, Valor) VALUES ($id, $valor);";
                cmd.Parameters.AddWithValue("$id", atributoId);
                cmd.Parameters.AddWithValue("$valor", opcao.Trim());
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return atributoId;
        }

        private static int ProximaOrdem(SqliteConnection conn, SqliteTransaction tx, int categoriaId)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
SELECT COALESCE(MAX(Ordem), 0) + 1
FROM Atributo
WHERE CategoriaId = $cat;";
            cmd.Parameters.AddWithValue("$cat", categoriaId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void MoverAtributo(int atributoId, int direcao)
        {
            using var conn = Abrir();
            using var tx = conn.BeginTransaction();

            int categoriaId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "SELECT CategoriaId FROM Atributo WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", atributoId);
                var resultado = cmd.ExecuteScalar();
                if (resultado is null)
                {
                    tx.Rollback();
                    return;
                }
                categoriaId = Convert.ToInt32(resultado);
            }

            var ids = new List<int>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
SELECT Id FROM Atributo
WHERE CategoriaId = $cat
ORDER BY Ordem, Id;";
                cmd.Parameters.AddWithValue("$cat", categoriaId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    ids.Add(reader.GetInt32(0));
            }

            var indice = ids.IndexOf(atributoId);
            var alvo = indice + direcao;

            if (indice < 0 || alvo < 0 || alvo >= ids.Count)
            {
                tx.Rollback();
                return;
            }

            (ids[indice], ids[alvo]) = (ids[alvo], ids[indice]);

            for (var i = 0; i < ids.Count; i++)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "UPDATE Atributo SET Ordem = $ordem WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$ordem", i + 1);
                cmd.Parameters.AddWithValue("$id", ids[i]);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public static void ExcluirAtributo(int atributoId)
        {
            using var conn = Abrir();
            using var tx = conn.BeginTransaction();

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
DELETE FROM ProdutoAtributo WHERE AtributoId = $id;
DELETE FROM AtributoOpcao   WHERE AtributoId = $id;
DELETE FROM Atributo        WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", atributoId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}
