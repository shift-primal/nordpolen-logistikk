using Npgsql;

namespace Api.Features.Children;

public class ChildRepository(NpgsqlDataSource db)
{
	private const string Columns = "id, name, birth_date, country, created_at";
}
