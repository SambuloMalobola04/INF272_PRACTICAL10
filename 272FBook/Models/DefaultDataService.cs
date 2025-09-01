using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;
        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }

        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();
            string getQuery1 = "SELECT ID, FirstName, LastName, Grade FROM Students WHERE Grade BETWEEN @Min AND @Max";

            SqlConnection connection = null;
            SqlCommand cmd;
            SqlDataReader reader;

            connection = new SqlConnection(ConnectionString);
            cmd = new SqlCommand(getQuery1, connection);
            cmd.Parameters.AddWithValue("@Min", min);
            cmd.Parameters.AddWithValue("@Max", max);

            try
            {
                connection.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        FirstName = reader["FirstName"].ToString(),
                        Surname = reader["LastName"].ToString(),
                        Grade = Convert.ToInt32(reader["Grade"])
                    });
                }
            }

            catch (Exception err)
            {
                
            }

            finally
            {
             connection.Close();   
            }

            return students;
        }



        public List<Student> getAllStudentsBySexAndMarkRange(string sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            string getQuery1 = "SELECT ID, FirstName, LastName, Grade, Sex FROM Students " +
                               "WHERE Grade BETWEEN @Min AND @Max AND Sex = @Sex";

            SqlConnection connection = null;
            SqlCommand cmd;
            SqlDataReader reader;
            connection = new SqlConnection(ConnectionString);
            cmd = new SqlCommand(getQuery1, connection);
            cmd.Parameters.AddWithValue("@Min", min);
            cmd.Parameters.AddWithValue("@Max", max);
            cmd.Parameters.AddWithValue("@Sex", sex);

            try
            {
                connection.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        FirstName = reader["FirstName"].ToString(),
                        Surname = reader["LastName"].ToString(),
                        Grade = Convert.ToInt32(reader["Grade"]),
                        Sex = reader["Sex"].ToString()
                    });
                }
            }
            catch (Exception err)
            {
               
            }
            finally
            {
                connection.Close();
            }

            return students;
        }


        public List<Image> getAllImages()
        {
            List<Image> images = new List<Image>();
            string getQuery3 = "SELECT ID, StudentID, B64Image FROM Images";

            SqlConnection connection = null;
            SqlCommand cmd;
            SqlDataReader reader;
            connection = new SqlConnection(ConnectionString);
            cmd = new SqlCommand(getQuery3, connection);

            try
            {
                connection.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    images.Add(new Image
                    {
                        StudentID = Convert.ToInt32(reader["StudentID"]),
                        ImageRaw = reader["B64Image"].ToString()
                    });
                }
            }
            catch (Exception err)
            {
                
            }
            finally
            {
                    connection.Close();       
            }

            return images;
        }

    }
}




