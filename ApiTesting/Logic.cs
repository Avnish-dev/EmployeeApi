using ApiTesting.Model;
using System.Data;
using System.Data.SqlClient;

namespace ApiTesting
{
    public class Logic
    {
        private readonly string _connectionstring;

        public Logic(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("Admin");

        }
        public void insert(EmpModel empModel)
        {
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Insert_sp", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpName", empModel.EmpName);
                    cmd.Parameters.AddWithValue("@Password", empModel.Password);
                    cmd.Parameters.AddWithValue("@Role", empModel.Role);
                    cmd.Parameters.AddWithValue("@Department", empModel.Department);


                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public List<EmpModel> ListofEmp()
        {
            List<EmpModel> modeblobj = new List<EmpModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionstring))
                {
                    SqlCommand cmd = new SqlCommand("ListofEmp_sp", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);


                    foreach (DataRow dr in dt.Rows)
                    {
                        EmpModel empModel = new EmpModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            EmpName = Convert.ToString(dr["EmpName"]),
                            Password = Convert.ToString(dr["Password"]),
                            Role = Convert.ToString(dr["Role"]),
                            Department = Convert.ToString(dr["Department"])

                        };
                        modeblobj.Add(empModel);

                    }

                }
            }
            catch (Exception ex)

            {
                throw ex;
            }
            return modeblobj;
        }


        public void update(EmpModel empModel)
        {
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Update_Sp", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", empModel.Id);
                    cmd.Parameters.AddWithValue("@EmpName", empModel.EmpName);
                    cmd.Parameters.AddWithValue("@Password", empModel.Password);
                    cmd.Parameters.AddWithValue("@Role", empModel.Role);
                    cmd.Parameters.AddWithValue("@Department", empModel.Department);


                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Delete_sp", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }
    }
}
