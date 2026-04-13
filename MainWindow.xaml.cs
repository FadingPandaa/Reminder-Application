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

namespace Reminder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //creating an instancefor the class get_reminder(global)
        get_reminder reminder = new get_reminder();
        string hold_task = string.Empty;
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void set_reminder(object sender, RoutedEventArgs e)
        {
            //temp var to collect user's input
            string temp_usertask = user_task.Text.ToString();

            //check if empty or not
            if (reminder.validate_input(temp_usertask) != "found")
            {
                //show error msg 
                MessageBox.Show(reminder.validate_input(temp_usertask));
                return;
            }
          
            // if all validated , then check for the tasks
           

            if (temp_usertask.Contains("add task") )
            {
                //replace the found task on add task
                string get_description = temp_usertask.Replace("add task", "");
                
                MessageBox.Show("task added: with description"+ get_description);


                //add task message to the list view
                chat_append.Items.Add("task added : with description" + get_description + "\nWould you like a reminder?");

                //then assign the task to the global var
                hold_task = get_description;


                //messagebox.show("task added: with description +get_description")
            }
            else if (temp_usertask.Contains("remind"))
            {
                //check task holder 
                   if (hold_task!="")
                {
                    //gett the day in user's input
                    string hold_day = reminder.get_days(temp_usertask);

                    //check if today
                    if (hold_day=="today")
                    {
                        //get the msg
                        if (reminder.today_date(hold_task, hold_day) != "error")
                        {
                            //Add to list
                            chat_append.Items.Add(reminder.today_date(hold_task, hold_day));


                        }
                        else
                        {
                            chat_append.Items.Add("sorry,  system chatbot failed to add task.");
                        }
                    }
                    else
                    {
                        //get to calculate the days 
                        if (reminder.get_reminderDate(hold_task, hold_day)=="done")
                        {
                            chat_append.Items.Add("great, i will  remind you in " + hold_day + "days" );
                        }
                    }
                        

                   // MessageBox.Show("Remind days are" + hold_day);   
                }
                else
                {
                    //show  error msg
                    System.Console.Beep();
                    chat_append.Items.Add("No task was set to remind you");
                }

                
            }//end of else if statement

             if(temp_usertask.Contains("shows"))
            {
                chat_append.Items.Add("Your reminds");
                chat_append.Items.Add(reminder.get_remind());
            }

        }
    }
}
