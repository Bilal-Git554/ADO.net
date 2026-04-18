using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Students_Info
{
    internal class Logics : Connection
    {
        Connection connection = new Connection();
        public bool repeat_process = false;
        public string name { get; set; }
        public int total_Students { get; set; }
        public string id { get; set; }
        public string age { get; set; }

        public bool insert_Students = false;

        public string Id = "Id";
        public string Name = "Name";
        public string Age = "Age";
        public string table_name { get; set; }
        
       
        public void Check_Choice(string choice_input)
        {
            if(string.IsNullOrEmpty(choice_input) || choice_input.All(char.IsLetter))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Letters.");
            }
        }

        public void Check_Exceptions_Table_Creation(string table_name)
        {
            if (string.IsNullOrEmpty(table_name) || table_name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers.");
            }
        }


        public void  Check_Id_Exception_Insert_Table(string id)
        {
            if(string.IsNullOrEmpty(id) || id.All(char.IsLetter))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Letters.");
            }

        }
        public void Check_Name_Exception_Insert_Table(string name)
        {
            if(string.IsNullOrEmpty(name) || name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers.");
            }
        }
        public void Check_Age_Exception_Insert_Table(string age)
        {
            if(string.IsNullOrEmpty(age) || age.All(char.IsLetter))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Letters.");
            }
        }

        public void Check_Show_Table(string show_table_name)
        {
            if (string.IsNullOrEmpty(show_table_name) || show_table_name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers");
            }

        }

        public void Check_Update_Table_Name(string update_table_name)
        {
            if (string.IsNullOrEmpty(update_table_name) || update_table_name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers.");
            }
        }
        public void Check_Update_Name(string update_name)
        {
            if (string.IsNullOrEmpty(update_name) || update_name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers.");
            }
        }
        public void Check_Update_Id(string update_id)
        {
            if(string.IsNullOrEmpty(update_id) || update_id.All(char.IsLetter))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Letters.");
            }
        }

        public void Check_Delete_Employee(string delete_employee_table_name)
        {
            if(string.IsNullOrEmpty(delete_employee_table_name) || delete_employee_table_name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers.");
            }
        }
        public void Check_Delete_Id(string id)
        {
            if(string.IsNullOrEmpty(id) || id.All(char.IsLetter))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Letters.");
            }
        }


        public void Check_Delete_Table(string delete_table_name)
        {
          if(string.IsNullOrEmpty(delete_table_name) || delete_table_name.All(char.IsDigit))
            {
                Console.WriteLine("This Field Cannot Be Empty (OR) Numbers");
            }
        }

        public void Creating_Employee_Table_and_Insert_Employee()
        {
            Console.WriteLine("This is Employee Creating Table Here");
            Console.WriteLine("Enter the Table Name Here:");
            table_name = Console.ReadLine();
            Check_Exceptions_Table_Creation(table_name);
            string creating_table_query = $"create table {table_name}({Id} int primary key,{Name} varchar(50) not null,{Age} int check({Age}>18))";
            using (SqlConnection con = new SqlConnection(connection.conStr))
            {
                SqlCommand cmd = new SqlCommand(creating_table_query, con);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == -1)
                {
                    Console.WriteLine($"Table Created With the name of {table_name}");
                }
                else
                {
                    Console.WriteLine("Table is Not Created!");
                }
            }
                Console.WriteLine($"Do You Want To Insert into {table_name} Y or N");
                insert_Students = Console.ReadKey().KeyChar.ToString().ToUpper() == "Y";
            while (insert_Students == true)
            {
                Console.WriteLine("\n");
                Console.WriteLine("Enter No.of.Employees Info to Insert:");
                total_Students = int.Parse(Console.ReadLine());
                for (int i = 0; i < total_Students; i++)
                {
                    Console.WriteLine("Enter Your Id No:");
                    id = Console.ReadLine();
                    Check_Id_Exception_Insert_Table(id);
                    int Convert_id = Convert.ToInt32(id);
                    Console.WriteLine("Enter Your Name:");
                    name = Console.ReadLine();
                    Check_Name_Exception_Insert_Table(name);
                    Console.WriteLine("Enter Your Age:");
                    age = Console.ReadLine();
                    Check_Age_Exception_Insert_Table(age);
                    int Convert_age = Convert.ToInt32(age);

                    string insert_query = $"insert into {table_name}({Id},{Name},{Age})" +
                        " values (@id,@name,@age)";
                    using (SqlConnection con = new SqlConnection(connection.conStr))
                    {
                        SqlCommand cmd = new SqlCommand(insert_query, con);
                        cmd.Parameters.AddWithValue("@id",Convert_id);
                        cmd.Parameters.AddWithValue("@name",name);
                        cmd.Parameters.AddWithValue("@age",Convert_age);
                        con.Open();
                        int rows=cmd.ExecuteNonQuery();
                        if(rows > 0)
                        {
                            Console.WriteLine("Inserted Successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Cannot Insert the Value...");
                        }
                       
                    }

                }
                Console.WriteLine($"Do You Want To Insert into {table_name} Y or N");
                insert_Students = Console.ReadKey().KeyChar.ToString().ToUpper() == "Y";
                Console.WriteLine();
            }
        }


        public void Showing_Employee()
        {
            Console.WriteLine("This is the Employee Info:");
            Console.WriteLine("Enter the Table Name:");
            string show_table_name = Console.ReadLine();
            Check_Show_Table(show_table_name);
            Console.WriteLine("Id    |   Name   |    Age");
            string show_query = $"select {Id},{Name},{Age} from {show_table_name} ";
            using(SqlConnection con = new SqlConnection(connection.conStr))
            {
                SqlCommand cmd = new SqlCommand(show_query,con);
                con.Open() ;
                SqlDataReader reader = cmd.ExecuteReader();
                while(reader.Read())
                {
                    Console.WriteLine(
                        reader[$"{Id}"]+"\t"+
                        reader[$"{Name}"]+"\t"+
                        reader[$"{Age}"]);
                }
            }
        }

        public void Update_Employee()
        {
            Console.WriteLine("This is Employee Update:");
            Console.WriteLine("Enter the Table Name:");
            string update_table_name = Console.ReadLine();
            Check_Update_Table_Name(update_table_name);
            Console.WriteLine("Enter Your Name To Be Update:");
            string update_name = Console.ReadLine();
            Check_Update_Name(update_name);
            Console.WriteLine("Enter Your Id To Update:");
            string update_id = Console.ReadLine();
            Check_Update_Id(update_id);
            int Convert_update_id = Convert.ToInt32(update_id);
            string update_query = $"update {update_table_name} set {Name}=@name where {Id}=@id";
            using(SqlConnection con = new SqlConnection(connection.conStr))
            {
                SqlCommand cmd = new SqlCommand(update_query, con);
                con.Open() ;
                cmd.Parameters.AddWithValue("@name", update_name);
                cmd.Parameters.AddWithValue("@id",Convert_update_id);
                int rows = cmd.ExecuteNonQuery();
                if(rows > 0)
                {
                    Console.WriteLine("Updated Successfully!");
                }
                else
                {
                    Console.WriteLine("Not Updated...");
                }
            }

        }


        public void Delete_Employee()
        {
            Console.WriteLine("This Employee Deletion:");
            Console.WriteLine("Enter the Table Name:");
            string delete_employee_table_name = Console.ReadLine();
            Check_Delete_Employee(delete_employee_table_name);
            Console.WriteLine("Enter the Id:");
            string id=Console.ReadLine();
            Check_Delete_Id(id);
            int Convert_id=Convert.ToInt32(id);
            string delete_query = $"delete from {delete_employee_table_name} where {Id}=@id";
            using (SqlConnection con = new SqlConnection(connection.conStr))
            {
                SqlCommand cmd = new SqlCommand(delete_query,con);
                cmd.Parameters.AddWithValue("@id",Convert_id);
                con.Open();
                int rows=cmd.ExecuteNonQuery();
                if(rows > 0)
                {
                    Console.WriteLine("Employee Deleted");
                }
                else
                {
                    Console.WriteLine("Employee is Not Deleted");
                }
            }

        }

        public void Delete_Table()
        {
            Console.WriteLine( "Enter the Table Name: ");
            string delete_table_name = Console.ReadLine();
            Check_Delete_Table(delete_table_name);
            string delete_table_query = $"drop table {delete_table_name}";
            using(SqlConnection con = new SqlConnection(connection.conStr))
            {
                SqlCommand cmd = new SqlCommand(delete_table_query, con);
                con.Open();
                int rows=cmd.ExecuteNonQuery();
                if(rows == -1)
                {
                    Console.WriteLine("Table Deleted Successfully!");
                }
                else
                {
                    Console.WriteLine("Table Not Deleted...");
                }
            }
        }

    }
}
