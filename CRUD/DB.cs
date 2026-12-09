using System.Text;

namespace CRUD;
using MySqlConnector;

public class Database
{
    MySqlConnection connection = new MySqlConnection("Server=localhost;Uid=root;Pwd=insy;");
    
    
    public void Create(Person a)
    {
        connection.Open();
        string sql = "INSERT INTO htl_matura.Pupils VALUES (@param1,@param2, @param3)";

        MySqlCommand cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@param1", a._id);
        cmd.Parameters.AddWithValue("@param2", a._firstName);
        cmd.Parameters.AddWithValue("@param3", a._lastName);

        cmd.ExecuteNonQuery();
        connection.Close();
    }

    public string Read()
    {
        connection.Open();
        StringBuilder sb = new StringBuilder();
        MySqlCommand cmd = new MySqlCommand("SELECT * FROM htl_matura.Pupils", connection);
        MySqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            sb.Append($"{reader.GetInt32(0)} - ");
            sb.Append($"{reader.GetString(1)} ");
            sb.Append($"{reader.GetString(2)} ");
        }
        reader.Close();
        connection.Close();
        return sb.ToString();
    }

    public void Update(Person a)
    {
        connection.Open();
        string sql = "UPDATE htl_matura.Pupils SET FirstName = @param1, LastName = @param2 WHERE Id = @param3";

        MySqlCommand cmd = new MySqlCommand(sql, connection);

        cmd.Parameters.AddWithValue("@param1", a._firstName);
        cmd.Parameters.AddWithValue("@param2", a._lastName);
        cmd.Parameters.AddWithValue("@param3", a._id.ToString());
            
        cmd.ExecuteNonQuery();
        connection.Close();
    }

    public void Delete(Person a)
    {
        connection.Open();
        string sql = "DELETE FROM htl_matura.Pupils WHERE ID = @param1";

        MySqlCommand cmd = new MySqlCommand(sql, connection);
        
        cmd.Parameters.AddWithValue("@param1", a._id);
        cmd.ExecuteNonQuery();
        connection.Close();
    }

    
}