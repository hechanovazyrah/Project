using MySql.Data.MySqlClient;
using ServerSide.Data;
using ServerSide.Models;
using System.Data;

namespace ServerSide.Services
{
    public class StudentServices
    {
        private readonly Dbconnection _connectionString;

        public StudentServices(Dbconnection dbconnection)
        {
            _connectionString = dbconnection;
        }

        public async Task<List<Studentclass>> GetAllStudent()
        {
            var students = new List<Studentclass>();
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                //student_id fname mname lname gender age address
                await connection.OpenAsync();
                var sql = @"Select student_id, fname, mname, lname, gender, age, address FROM tblstudent";
                using (var command = new MySqlCommand(sql, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        students.Add(new Studentclass
                        {
                            student_id = reader.GetInt32("student_id"),
                            fname = reader.GetString("fname"),
                            mname = reader.GetString("mname"),
                            lname = reader.GetString("lname"),
                            gender = reader.GetString("gender"),
                            age = reader.GetInt32("age"),
                            address = reader.GetString("address"),
                        });
                    }
                }
                return students;


            }
        }
        public async Task <bool>AddStudent(Studentclass student)
        {
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                await connection.OpenAsync();
                var sql = @"INSERT INTO tblstudent (fname, mname, lname, gender, age, address)
                            Values (@fname, @mname, @lname, @gender, @age, @address)";

                using (var command = new MySqlCommand(sql,connection))
                {
                    command.Parameters.AddWithValue("@fname", student.fname);
                    command.Parameters.AddWithValue("@mname", student.mname);
                    command.Parameters.AddWithValue("@lname", student.lname);
                    command.Parameters.AddWithValue("@gender", student.gender);
                    command.Parameters.AddWithValue("@age", student.age);
                    command.Parameters.AddWithValue("@address", student.address);

                    var result = await command.ExecuteNonQueryAsync();
                    return result > 0;


                }


            }
        }

        public async Task<bool>UpdateStudent(int id,Studentclass student)
        {
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                await connection.OpenAsync();
                var sql = @"UPDATE tblstudent SET
                            fname=@fname,
                            mname=@mname,
                            lname=@lname,
                            gender=@gender,
                            age=@age,
                            address=@address
                            where student_id = @id";

                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@fname",student.fname);
                    command.Parameters.AddWithValue("@mname",student.mname);
                    command.Parameters.AddWithValue("@lname",student.lname);
                    command.Parameters.AddWithValue("@gender",student.gender);
                    command.Parameters.AddWithValue("@age",student.age);
                    command.Parameters.AddWithValue("@address",student.address);

                    var result = await command.ExecuteNonQueryAsync();
                    return result > 0;
                }



            }
        }

        public async Task<bool> Deletestudent(int id)
        {
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                await connection.OpenAsync();
                var sql = $"DELETE FROM tblstudent where student_id = @id";
                using (var command = new MySqlCommand(sql,connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    var result = await command.ExecuteNonQueryAsync();
                    return result > 0;
                }

            }
        }
       
    }
}
