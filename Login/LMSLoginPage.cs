namespace LearningManagementSystem
{

    public partial class LMSLoginPage : Form
    {
        //instantiate for login and sign up ctls
        private loginUserCtl loginPanel;
        private SignUpUserCtl signupPanel;

        

        public LMSLoginPage()
        {
            //start and center
            InitializeComponent();
            this.CenterToScreen();

            //instantiate variables for login and event signal
            loginPanel = new loginUserCtl();
            LoginPanel(loginPanel);
            loginPanel.ActionRequested += LoginPanel_ActionRequested;
            
            //sign up page variables
            signupPanel = new SignUpUserCtl();
            //event signal////////////////////////////

           
        }

        private void LoginPanel_ActionRequested(object? sender, string message)
        {
            if(message == "LogIn")
            {
                this.Hide();
                using(LMSPage lmsPage = new LMSPage { Owner = this })
                {
                    lmsPage.ShowDialog();
                }
                //this.Show();
                //this.Activate();
                this.Close();
            }
        }

        private void LoginPanel(UserControl loginControl)
        {
            loginPagePanel.Controls.Clear();
            loginControl.Dock = DockStyle.Fill;
            loginPagePanel.Controls.Add(loginControl);
        }

        private void stripLogin_Click(object sender, EventArgs e)
        {
            LoginPanel(loginPanel);
        }

        private void stripSignUp_Click(object sender, EventArgs e)
        {
            LoginPanel(signupPanel);
        }
    }
}
