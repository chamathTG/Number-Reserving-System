using Microsoft.Data.SqlClient;
using Number_Reserving_System.Resources;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Number_Reserving_System.Interfaces.AdminUC
{
    public partial class Information : UserControl
    {
        public Information()
        {
            InitializeComponent();
            LoadDataToInfoTable();

            DataObject.AddPastingHandler(SearchTB, BlockingPaste);
        }

        private void BlockingPaste(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand();
        }

        private void SearchTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex limit = new Regex("[^0-9vV]");
            e.Handled = limit.IsMatch(e.Text);
        }

        private void SearchTB_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private void ResetBttn_Click(object sender, RoutedEventArgs e)
        {
            LoadDataToInfoTable();
            SearchTB.Clear();
        }

        //----------- Database Connected Methods -----------

        DataBase db = new DataBase();

        private void LoadDataToInfoTable()
        {
            using (SqlConnection connection = db.GetConnection())
            {
                try
                {
                    connection.Open();
                    string Query = "SELECT * FROM Information";

                    SqlDataAdapter adapter = new SqlDataAdapter(Query, connection);
                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    InfoTable.ItemsSource = table.DefaultView;
                }
                catch (Exception ex)
                {
                    Message messageWin = new Message();
                    messageWin.OpacityHandler(Window.GetWindow(this));
                    messageWin.Width = 1300;
                    messageWin.MsgTB.FontSize = 16;
                    messageWin.TrueBttnTxt.Text = "OK";
                    messageWin.MsgTB.Text = ex.Message;
                    messageWin.ShowDialog();
                }
            }
        }

        private void SearchBttn_Click(object sender, RoutedEventArgs e)
        {
            Message messageWin = new Message();
            messageWin.OpacityHandler(Window.GetWindow(this));
            messageWin.TrueBttnTxt.Text = "OK";

            if (string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                messageWin.MsgTB.Text = "Enter the ID number!";
                messageWin.ShowDialog();

                return;
            }

            string IdNumber = SearchTB.Text.Trim();

            using (SqlConnection connection = db.GetConnection())
            {
                try
                {
                    connection.Open();
                    string Query = @"SELECT * FROM Information WHERE Id_Num = @pIdNumber ORDER BY Id DESC";

                    using (SqlCommand command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.Add("@pIdNumber", SqlDbType.VarChar, 15).Value = IdNumber;

                        using (SqlDataAdapter adapter =  new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count == 0)
                            {
                                InfoTable.ItemsSource = null;

                                messageWin.MsgTB.Text = "No person found for this ID number.";
                                messageWin.ShowDialog();
                            }

                            InfoTable.ItemsSource = table.DefaultView;
                        }
                    }
                }
                catch (Exception ex)
                {
                    messageWin.Width = 1300;
                    messageWin.MsgTB.FontSize = 16;
                    messageWin.MsgTB.Text = ex.Message;
                    messageWin.ShowDialog();
                }
            }
        }
    }
}
