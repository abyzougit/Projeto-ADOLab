using System.Data;
using Microsoft.Data.SqlClient;

/// <summary>
/// Classe de repositório para gerenciar entidades Aluno no banco de dados.
/// </summary>
public class AlunoRepository : IRepository<Aluno>
{
    /// <summary>
    /// Obtém ou define a string de conexão com o banco de dados.
    /// </summary>
    public string ConnectionString { get; set; }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="AlunoRepository"/>.
    /// </summary>
    /// <param name="connectionString">A string de conexão com o banco de dados.</param>
    public AlunoRepository(string connectionString)
    {
        ConnectionString = connectionString;
    }

    /// <summary>
    /// Garante que o esquema do banco de dados para a tabela Alunos exista.
    /// </summary>
    public void GarantirEsquema()
    {
        const string ddl = @"
        IF OBJECT_ID('dbo.Alunos', 'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Alunos (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Nome NVARCHAR(100) NOT NULL,
                Idade INT NOT NULL,
                Email NVARCHAR(100) NOT NULL,
                DataNascimento DATE NOT NULL
            );
        END";

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new SqlCommand(ddl, conn)
        {
            CommandType = CommandType.Text,
            CommandTimeout = 30
        };

        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Insere um novo registro de Aluno no banco de dados.
    /// </summary>
    /// <param name="nome">O nome do Aluno.</param>
    /// <param name="idade">A idade do Aluno.</param>
    /// <param name="email">O email do Aluno.</param>
    /// <param name="dataNascimento">A data de nascimento do Aluno.</param>
    /// <returns>O ID do Aluno recém-inserido.</returns>
    public int Inserir(
        string nome,
        int idade,
        string email,
        DateTime dataNascimento)
    {
        const string sql = @"
            INSERT INTO dbo.Alunos
                (Nome, Idade, Email, DataNascimento)
            VALUES
                (@Nome, @Idade, @Email, @DataNascimento);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.Add("@Nome", SqlDbType.NVarChar, 100).Value = nome;
        cmd.Parameters.Add("@Idade", SqlDbType.Int).Value = idade;
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
        cmd.Parameters.Add("@DataNascimento", SqlDbType.Date).Value =
            dataNascimento.Date;

        int id = Convert.ToInt32(cmd.ExecuteScalar());

        return id;
    }

    /// <summary>
    /// Recupera uma lista de todos os registros de Aluno.
    /// </summary>
    /// <returns>Uma lista de entidades Aluno.</returns>
    public List<Aluno> Listar()
    {
        const string sql = @"
            SELECT
                Id,
                Nome,
                Idade,
                Email,
                DataNascimento
            FROM dbo.Alunos
            ORDER BY Id;";

        var alunos = new List<Aluno>();

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new SqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(
                reader.GetOrdinal("Id"));

            string nome = reader.GetString(
                reader.GetOrdinal("Nome"));

            int idade = reader.GetInt32(
                reader.GetOrdinal("Idade"));

            string email = reader.GetString(
                reader.GetOrdinal("Email"));

            DateTime dataNascimento = reader.GetDateTime(
                reader.GetOrdinal("DataNascimento"));

            Aluno aluno = new Aluno(
                id,
                nome,
                idade,
                email,
                dataNascimento);

            alunos.Add(aluno);
        }

        return alunos;
    }

    /// <summary>
    /// Atualiza os dados de um registro de Aluno.
    /// </summary>
    /// <param name="id">O ID do Aluno.</param>
    /// <param name="nome">O novo nome do Aluno.</param>
    /// <param name="idade">A nova idade do Aluno.</param>
    /// <param name="email">O novo email do Aluno.</param>
    /// <param name="dataNascimento">A nova data de nascimento do Aluno.</param>
    /// <returns>O número de linhas afetadas.</returns>
    public int Atualizar(
        int id,
        string nome,
        int idade,
        string email,
        DateTime dataNascimento)
    {
        const string sql = @"
            UPDATE dbo.Alunos
            SET
                Nome = @Nome,
                Idade = @Idade,
                Email = @Email,
                DataNascimento = @DataNascimento
            WHERE Id = @Id;";

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Nome", SqlDbType.NVarChar, 100).Value = nome;
        cmd.Parameters.Add("@Idade", SqlDbType.Int).Value = idade;
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
        cmd.Parameters.Add("@DataNascimento", SqlDbType.Date).Value =
            dataNascimento.Date;

        return cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Exclui um registro de Aluno.
    /// </summary>
    /// <param name="id">O ID do Aluno.</param>
    /// <returns>O número de linhas afetadas.</returns>
    public int Excluir(int id)
    {
        const string sql = @"
            DELETE FROM dbo.Alunos
            WHERE Id = @Id;";

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        return cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Busca registros de Aluno com base em uma propriedade e valor.
    /// </summary>
    /// <param name="propriedade">
    /// A propriedade a ser pesquisada.
    /// </param>
    /// <param name="valor">
    /// O valor a ser pesquisado.
    /// </param>
    /// <returns>
    /// Uma lista de entidades Aluno correspondentes.
    /// </returns>
    public List<Aluno> Buscar(string propriedade, object valor)
    {
        // Lista de propriedades que podem ser usadas na busca.
        var colunasPermitidas = new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase)
        {
            { "Id", "Id" },
            { "Nome", "Nome" },
            { "Idade", "Idade" },
            { "Email", "Email" },
            { "DataNascimento", "DataNascimento" }
        };

        // Verifica se a propriedade informada é válida.
        if (!colunasPermitidas.TryGetValue(
                propriedade,
                out string? coluna))
        {
            throw new ArgumentException(
                $"A propriedade '{propriedade}' não é válida para busca.",
                nameof(propriedade));
        }

        string sql;

        // Para Nome e Email, usamos LIKE para permitir
        // buscas parciais.
        if (coluna == "Nome" || coluna == "Email")
        {
            sql = $@"
                SELECT
                    Id,
                    Nome,
                    Idade,
                    Email,
                    DataNascimento
                FROM dbo.Alunos
                WHERE {coluna} LIKE @Valor
                ORDER BY Id;";
        }
        else
        {
            sql = $@"
                SELECT
                    Id,
                    Nome,
                    Idade,
                    Email,
                    DataNascimento
                FROM dbo.Alunos
                WHERE {coluna} = @Valor
                ORDER BY Id;";
        }

        var alunos = new List<Aluno>();

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new SqlCommand(sql, conn);

        // Configura o parâmetro de acordo com a coluna.
        if (coluna == "Nome" || coluna == "Email")
        {
            cmd.Parameters.Add(
                "@Valor",
                SqlDbType.NVarChar,
                100).Value = $"%{valor}%";
        }
        else if (coluna == "Id")
        {
            cmd.Parameters.Add(
                "@Valor",
                SqlDbType.Int).Value = Convert.ToInt32(valor);
        }
        else if (coluna == "Idade")
        {
            cmd.Parameters.Add(
                "@Valor",
                SqlDbType.Int).Value = Convert.ToInt32(valor);
        }
        else if (coluna == "DataNascimento")
        {
            cmd.Parameters.Add(
                "@Valor",
                SqlDbType.Date).Value =
                Convert.ToDateTime(valor).Date;
        }

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(
                reader.GetOrdinal("Id"));

            string nome = reader.GetString(
                reader.GetOrdinal("Nome"));

            int idade = reader.GetInt32(
                reader.GetOrdinal("Idade"));

            string email = reader.GetString(
                reader.GetOrdinal("Email"));

            DateTime dataNascimento = reader.GetDateTime(
                reader.GetOrdinal("DataNascimento"));

            // Sua classe Aluno possui um construtor
            // que recebe esses cinco parâmetros.
            Aluno aluno = new Aluno(
                id,
                nome,
                idade,
                email,
                dataNascimento);

            alunos.Add(aluno);
        }

        return alunos;
    }
}