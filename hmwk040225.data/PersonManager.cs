using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace hmwk040225.data
{
    public class PersonManager
    {
        private readonly string _connectionString;
        public PersonManager(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddPeople(List<Person> people)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();
            command.CommandText = "Insert INTO Person(FirstName, LastName, Age)" +
                "Values(@firstName, @lastName, @age)";
            connection.Open();
            foreach (Person person in people)
            {
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@firstName", person.FirstName);
                command.Parameters.AddWithValue("@lastName", person.LastName);
                command.Parameters.AddWithValue("@age", person.Age);
                command.ExecuteNonQuery();
            }
            
        }
        public void DeletePeople(List<int> ids)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();
            List<string> stringIds = new List<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                stringIds.Add($"@id{i}");
            }
            command.CommandText = $"Delete from Person where Id IN ({string.Join(",", stringIds)})";
            for (int i = 0; i < ids.Count; i++)
            {
                command.Parameters.AddWithValue($"@id{i}", ids[i]);
            }
            connection.Open();
            command.ExecuteNonQuery();
        }
        public List<Person> GetPeople()
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();
            command.CommandText = "select * from person";
            List<Person> people = new List<Person>();
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                people.Add(FromReader(reader));
            }
            return people;
        }
        public Person FromReader(SqlDataReader reader)
        {
            var person = new Person
            {
                Id = (int)reader["Id"],
                FirstName = (string)reader["FirstName"],
                LastName = (string)reader["LastName"],
                Age = (int)reader["Age"]
            };
            return person;
        }
    }
}
