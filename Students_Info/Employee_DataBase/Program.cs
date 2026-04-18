using Students_Info;
using System;
class Program
{
    static void Main(string[] args)
    {
        Logics Students_Logic = new Logics();
        do
        {
            Console.WriteLine();
            Console.WriteLine("This is Employee DataBase Entry:" + " \n");
            Console.WriteLine("Enter Your Choice:" + "\n" +
                "1.Create Table and Insert Into Table " + "\n" +
                "2.Show   Employee" + "\n" +
                "3.Update Employee" + "\n" +
                "4.Delete Employee" + "\n"+
                "5.Delete Employee Table");
            string choice_input = Console.ReadLine();
            Students_Logic.Check_Choice(choice_input);
            int Convert_choice_input=Convert.ToInt32(choice_input);
            switch (Convert_choice_input)
            {
                case 1:
                    Students_Logic.Creating_Employee_Table_and_Insert_Employee();
                    break;

                case 2:
                    Students_Logic.Showing_Employee();
                    break;

                case 3:
                    Students_Logic.Update_Employee();
                    break;

                case 4:
                    Students_Logic.Delete_Employee();
                    break;

                case 5:
                    Students_Logic.Delete_Table();
                    break;

                default:
                    Console.WriteLine("Choose the Existing Options ");
                    break;
            }
            Console.WriteLine("Do you Want To Create  Insert  See or Delete Again Y or N");
            Console.WriteLine("============================================================");
            Students_Logic.repeat_process = Console.ReadKey().KeyChar.ToString().ToUpper() == "Y";
        }
        while (Students_Logic.repeat_process == true);

    }
}
