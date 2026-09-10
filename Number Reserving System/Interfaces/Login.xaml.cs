using MaterialDesignThemes.Wpf;
using Microsoft.Data.SqlClient;
using Number_Reserving_System.Interfaces.AdminUC;
using Number_Reserving_System.Resources;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.RightsManagement;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Number_Reserving_System.Interfaces
{
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
            this.SourceInitialized += OnSourceInitialized;

            DataObject.AddPastingHandler(UsernameTB, BlockingPaste);
            DataObject.AddPastingHandler(PassPB, BlockingPaste);
        }

        //-- This part removes the default rounded corners of windows 11 ---------------

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;

            int cornerPreference = 1;
            DwmSetWindowAttribute(hwnd, 33, ref cornerPreference, sizeof(int));
        }

        [DllImport("dwmapi.dll")]

        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int dwAttribute,
            ref int pvAttribute,
            int cbAttribute);

        //------------------------------------------------------------------------------

        private void CloseBttn_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void MinimizeBttn_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BlockingPaste(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand();
        }

        private void WindowLaunchManager(string Role)
        {
            Admin adminWin = new Admin();
            Register registerWin = new Register();

            switch (Role)
            {
                case "A":
                    adminWin.Show();
                    this.Close();

                    break;

                case "O":
                    adminWin.MainContent.Content = new Numbers();
                    adminWin.Show();
                    adminWin.UsersBttn.IsEnabled = false;
                    this.Close();

                    break;

                case "V":
                    registerWin.Show();
                    this.Close();

                    break;
            }
        }

        private void UsernameTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex limit = new Regex("[^a-zA-Z0-9@_]");
            e.Handled = limit.IsMatch(e.Text);
        }

        private void UsernameTB_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private void PassPB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex limit = new Regex("[^a-zA-Z0-9@#*_]");
            e.Handled = limit.IsMatch(e.Text);
        }

        private void PassPB_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        //----------- Database Connected Methods -----------

        DataBase db = new DataBase();

        private void LoginBttn_Click(object sender, RoutedEventArgs e)
        {
            Message messageWin = new Message();
            messageWin.OpacityHandler(this);
            messageWin.TrueBttnTxt.Text = "OK";

            if (string.IsNullOrWhiteSpace(UsernameTB.Text) && string.IsNullOrWhiteSpace(PassPB.Password))
            {
                messageWin.MsgTB.Text = "Enter login details!";
                messageWin.ShowDialog();

                return;
            }
            else if (string.IsNullOrWhiteSpace(UsernameTB.Text))
            {
                messageWin.MsgTB.Text = "Enter the username!";
                messageWin.ShowDialog();

                return;
            }
            else if (string.IsNullOrWhiteSpace(PassPB.Password))
            {
                messageWin.MsgTB.Text = "Enter the password!";
                messageWin.ShowDialog();

                return;
            }

            string DraftUsername = UsernameTB.Text;
            string DraftPassword = PassPB.Password;

            using (SqlConnection connection = db.GetConnection())
            {
                try
                {
                    connection.Open();

                    string Query = @"SELECT Role FROM Logins WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand command  = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", DraftUsername);
                        command.Parameters.AddWithValue("@Password", DraftPassword);

                        object result = command.ExecuteScalar();

                        if (result == null)
                        {
                            messageWin.MsgTB.Text = "Invalid username or password!";
                            messageWin.ShowDialog();

                            UsernameTB.Clear();
                            PassPB.Clear();

                            return;
                        }

                        string Role = result.ToString().Trim();

                        WindowLaunchManager(Role);
                    }
                }
                catch (SqlException ex)
                {
                    messageWin.MsgTB.Text = "Connection to database failed!";
                    messageWin.ShowDialog();
                }
                catch (Exception ex)
                {
                    messageWin.MsgTB.Text = ex.Message;
                    messageWin.ShowDialog();
                }
            }
        }
    }
}
