using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;

namespace Hotel_Management_System
{
    public class Login
    {
        private string _Username;
        private string _Password;
        private string Username
        {
            get => _Username;
            set
            {
                _Username = value;
            }
        }
        private string Password
        {
            get => _Password;
            set
            {
                _Password = value;
            }
        }
        protected Login() { }
        public Login(string usr, string pass, string authority = "Receptionist")
        {
            Username = usr;
            Password = pass;
            AddNewLogin(authority);
        }
/*
This is a code snippet written in C#.
It defines a class with three private string fields: _username, _password, 
and username.These fields are used to store values for a login system,
where a user can enter their username and password to access some system.

The class also has two private properties, username and password,
which have a getter and a setter.When the value of the username or password
property is changed, the new value is stored in the _username or _password field,
respectively.

The class also has a protected method called login(), which is not used in
this code snippet.

Finally, there is a public constructor method,
login(string usr, string pass, string authority = "receptionist").
This constructor takes three arguments: a username, a password,
and an optional authority(which defaults to "receptionist").
When a new login object is created using this constructor,
the input username and password values are stored in
the _username and _password fields, respectively.And the addnewlogin() method
is called with the input authority value.
*/
        //------------------------------------------------------------------------------------------------
        public static object[] IsAdmin(string usr)
        {
            object[] adminInfo = new object[2];
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (usr != "")
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM LoginsOfManagers WHERE Username = @usr;";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("usr", usr);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        adminInfo[0] = true;
                        adminInfo[1] = "Manager";
                        conn.Close();
                        return adminInfo;
                    }
                    string qry1 = "SELECT count(*) FROM LoginsOfRecep WHERE username = @usr1 ;";
                    SqlCommand cmd1 = new SqlCommand(qry1, conn);
                    cmd1.Parameters.AddWithValue("usr1", usr);
                    int count1 = (int)cmd1.ExecuteScalar();

                    if (count1 > 0)
                    {
                        adminInfo[0] = true;
                        adminInfo[1] = "Receptionist";
                        conn.Close();
                        return adminInfo;
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
                else
                    throw new Exception();

            }
            catch (Exception ex)
            {
                adminInfo[0] = false;
                adminInfo[1] = "none";
                conn.Close();
                return adminInfo;
            }
        }
        /*
This is a C# code function named "isadmin" that takes a string argument called "usr" and returns
an object array. The function checks whether the given username is an admin,
either a manager or a receptionist, by querying and checking the count of the username in
two different tables in a SQL Server database named "hmsdb.mdf" using the provided connection string.
If the username exists in either table, the function stores "true" as the first element
and either "manager" or "receptionist" as the second element in the object array,
and returns the array. If the username is not found, an exception is thrown,
and the function returns "false" as the first element and "none" as the second element in the object
array. If the username argument is empty, another exception is thrown.
        */
       //------------------------------------------------------------------------------------------------
        public static bool pop(string usr, string authority = "Receptionist")
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (usr.Trim() != "")
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    switch (authority)
                    {
                        case "Manager":
                            string qry = "DELETE FROM LoginsOfManagers WHERE Username = @user;";
                            SqlCommand cmd = new SqlCommand(qry, conn);
                            cmd.Parameters.AddWithValue("user", usr);
                            int count = cmd.ExecuteNonQuery();
                            if (count > 0)
                            {
                                conn.Close();
                                return true;
                            }
                            else
                            {
                                throw new Exception("Failed pop");
                            }
                        case "Receptionist":
                            string qry1 = "DELETE FROM LoginsOfRecep WHERE username = @user1;";
                            SqlCommand cmd1 = new SqlCommand(qry1, conn);
                            cmd1.Parameters.AddWithValue("user1", usr);
                            int count1 = cmd1.ExecuteNonQuery();
                            if (count1 > 0)
                            {
                                conn.Close();
                                return true;
                            }
                            else
                            {
                                throw new Exception("Failed pop");
                            }
                        default:
                            throw new Exception("Failed pop");

                    }


                }
                else
                    throw new Exception("Failed pop");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
        /*
This is a C# code snippet that defines a public static method named "pop".
The method takes two string parameters, namely "usr" and "authority",
where "authority" is an optional parameter that has a default value of "receptionist".

The method attempts to delete a record from a SQL database table based on the value of the "usr"
parameter and the "authority" parameter.It uses a switch statement to determine which table to delete
from based on the "authority" parameter.

If the delete operation is successful, the method returns true. If an exception is caught
during the operation, the method returns false and displays the error message in a message box.
*/
        //-----------------------------------------------------------------------------------------------
        private bool AddNewLogin(string authority)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if ((bool)IsAdmin(Username)[0])
                    throw new Exception("user Is already Admin");
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                switch (authority)
                {
                    case "Manager":
                        string qry = "INSERT INTO LoginsOfManagers ( Username, Password ) VALUES ( @usr, @pass );";
                        SqlCommand cmd = new SqlCommand(qry, conn);
                        cmd.Parameters.AddWithValue("usr", Username);
                        cmd.Parameters.AddWithValue("pass", Password);
                        int x = cmd.ExecuteNonQuery();
                        if (x > 0)
                        {
                            conn.Close();
                            return true;
                        }
                        else
                        {
                            throw new Exception("Failed to add new login");
                        }
                    case "Receptionist":
                        string qry1 = "INSERT INTO LoginsOfRecep ( username, password ) VALUES ( @usr, @pass );";
                        SqlCommand cmd1 = new SqlCommand(qry1, conn);
                        cmd1.Parameters.AddWithValue("usr", Username);
                        cmd1.Parameters.AddWithValue("pass", Password);
                        int x1 = cmd1.ExecuteNonQuery();
                        if (x1 > 0)
                        {
                            conn.Close();
                            return true;
                        }
                        else
                        {
                            throw new Exception("Failed to add new login");
                        }
                    default:
                        throw new Exception("Failed to add new login");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }

        }
        /*
This is a C# code snippet for adding a new login to a database table.
The method takes a string parameter called "authority" which determines if the new login is for
a manager or receptionist. The code connects to a SQL Server database and executes
an INSERT statement based on the "authority" value. If the insert is successful,
the method returns true, otherwise, it throws an exception and returns false.
The code also checks if the user is already an admin before adding a new login.
        */
        //-----------------------------------------------------------------------------------------------
        public static bool authentication(string user, string Pass, string authority = "Receptionist")
        {

            bool flag = false;
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (authority == "Manager")
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM LoginsOfManagers WHERE Username = @usr AND Password = @pass;";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("usr", user);
                    cmd.Parameters.AddWithValue("pass", Pass);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        flag = true;
                        Session_Info.SetSession(user, Pass, "Manager");
                    }
                    //....
                    //....

                }
                else if (authority == "Receptionist")
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM LoginsOfRecep WHERE username = @usr AND password = @pass;";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("usr", user);
                    cmd.Parameters.AddWithValue("pass", Pass);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        flag = true;
                        Session_Info.SetSession(user, Pass);
                    }
                    //....                        //....
                    //....
                    //....
                }
                conn.Close();
                return flag;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
        /*
This is a C# method with the name `authentication` which takes three parameters:
a `string` called `user`, a `string` called `pass`,
and an optional `string` called `authority` which, if not provided, defaults to `"receptionist"`.

The method connects to a Microsoft SQL Server database using a connection string that specifies
the name of the database file and other options.

The body of the method includes two blocks of code that are executed conditionally based on
the value of the `authority` parameter.Each block of code executes a SQL query that counts
the number of rows in a specified table where the `username` and `password` fields both match
the given `user` and `pass` values.If the count is greater than 0,
the method sets a boolean variable called `flag` to `true` and calls a method called `setsession`
to store the user, pass, and authority (either `"receptionist"` or `"manager"`)
in a session_info object.

Finally, the method closes the database connection and returns the `flag` variable,
which will be `true` if the user is authenticated successfully or `false` if an error occurred
or if the user is not authorized.If an exception occurs during the method execution,
it displays a message box with the error message and returns `false`.
*/
        //-----------------------------------------------------------------------------------------------
    }
}