using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TextboxTesting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int balance;
        private List<string> transectionhistory = new List<string>();
 

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Credit_Button(object sender, RoutedEventArgs e)
        {
            string amount = Input_Amount.Text;
            if (!string.IsNullOrEmpty(amount))
            {
                if (int.TryParse(amount, out int value))
                {
                    balance += value;
                    string record = $"Credited {value} | Balance : {balance} | {DateTime.Now}";
                    transectionhistory.Add(record);

                    MessageBox.Show($"Amount Credited {value} \nCurrent Balance: {balance}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Please enter a valid number.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Enter amount to be credited", "Warning",
                      MessageBoxButton.OK, MessageBoxImage.Warning);
            }


        }

        private void Balance_Button(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Balance is : - {balance}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Debit_Button(object sender, RoutedEventArgs e)
        {
            string amount = Input_Amount.Text;
            if (!string.IsNullOrEmpty(amount))
            {
                if(int.TryParse(amount,out int value))
                {
                    if(value<=balance)
                    {
                        balance-=value;
                        string record = $"Debited {value} | Balance : {balance} | {DateTime.Now}";
                        transectionhistory.Add(record);
                        MessageBox.Show($"Amount Debited {value} \nCurrent Balance: {balance}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                    
                }
                MessageBox.Show("Amount is more than balance", "Warning", MessageBoxButton.OK, MessageBoxImage.Information);
                return;

            }
            MessageBox.Show("Enter the Amount", "Failure", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void History_Click(object sender, RoutedEventArgs e)
        {
            if (transectionhistory.Count > 0)
            {
                string historyText = string.Join("\n", transectionhistory);
                MessageBox.Show(historyText, "Transaction History",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("No transactions yet.", "History",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
