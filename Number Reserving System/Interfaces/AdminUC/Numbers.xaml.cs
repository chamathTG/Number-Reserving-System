using Microsoft.Data.SqlClient;
using Number_Reserving_System.Resources;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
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
    public partial class Numbers : UserControl
    {
        public Numbers()
        {
            InitializeComponent();
            LoadNumbersToTable();
        }

        private int SelectedId = 0;

        private void NumResetBttn_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void NumberTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NumberTable.SelectedItem is DataRowView row)
            {
                SelectedId = Convert.ToInt32(row["Id"]);
            }
        }

        //----------- Database Connected Methods -----------

        DataBase db = new DataBase();

        private void LoadNumbersToTable()
        {
            using (SqlConnection connection = db.GetConnection())
            {
                try
                {
                    connection.Open();
                    string Query = "SELECT Id, Name, Id_Num, Service, Number FROM Information";

                    SqlDataAdapter adapter = new SqlDataAdapter(Query, connection);
                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    NumberTable.ItemsSource = table.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Contact the Admin !");
                }
            }
        }

        private void DelNumBttn_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                Message messageWin = new Message();
                messageWin.OpacityHandler(this);
                messageWin.TrueBttnTxt.Text = "OK";

                try
                {
                    connection.Open();
                    string Query = @"DELETE FROM Information WHERE Id = @pId";

                    using (SqlCommand command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@pId", SelectedId);

                        int AffectedRows = command.ExecuteNonQuery();

                        if (AffectedRows > 0)
                        {
                            LoadNumbersToTable();

                            messageWin.MsgTB.Text = "Number deleted successfully.";
                            messageWin.ShowDialog();
                        }
                        else
                        {
                            messageWin.MsgTB.Text = "Select the number !";
                            messageWin.ShowDialog();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Contact the Admin!");
                }
            }
        }
    }
}
