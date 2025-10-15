namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int jump = 100;
        private int horizontal = 100, vertical = 100;
        private int timer = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            horizontal += 100;
            if (horizontal < 700)
            {
                textBox1.Location = new Point(horizontal, vertical);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Message", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            textBox2.Text = "UP";
            this.Top -= jump;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Error!?", "Alert", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
            textBox2.Text = "RIGHT";
            this.Left += jump;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Do you want to quit?", "Agree", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            textBox2.Text = "DOWN";
            this.Top += jump;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Error!", "Alert", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
            textBox2.Text = "LEFT";
            this.Left -= jump;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            timer = 0;
            textBox3.Text = timer.ToString();
            timer1.Start();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private Random random=new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {
            int r = random.Next(256);
            int g = random.Next(256);
            int b = random.Next(256);

            textBox3.BackColor = Color.FromArgb(r, g, b);

            if (timer < 10)
            {
                timer++;
                textBox3.Text = timer.ToString();
                
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Timer ran out!");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
