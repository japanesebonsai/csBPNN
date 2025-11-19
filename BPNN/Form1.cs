namespace BPNN
{
    using Backprop;
    public partial class Form1 : Form
    {
        NeuralNet nn;
        int epochs = 0;
        int hiddenlayers = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "" || textBox7.Text == "")
            {
                MessageBox.Show("Please enter valid numbers for hidden neurons and epochs.");
                return;
            }

            hiddenlayers = Convert.ToInt32(textBox6.Text);
            epochs = Convert.ToInt32(textBox7.Text);

            nn = new NeuralNet(4, hiddenlayers, 1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (hiddenlayers == 0 || epochs == 0)
            {
                MessageBox.Show("Please enter valid numbers for hidden neurons and epochs.");
                return;
            }
            for (int i = 0; i < epochs; i++)
            {
                trainingSet(0, 0, 0, 0, 0);
                trainingSet(0, 0, 0, 1, 0);
                trainingSet(0, 0, 1, 0, 0);
                trainingSet(0, 0, 1, 1, 0);
                trainingSet(0, 1, 0, 0, 0);
                trainingSet(0, 1, 0, 1, 0);
                trainingSet(0, 1, 1, 0, 0);
                trainingSet(0, 1, 1, 1, 0);
                trainingSet(1, 0, 0, 0, 0);
                trainingSet(1, 0, 0, 1, 0);
                trainingSet(1, 0, 1, 0, 0);
                trainingSet(1, 0, 1, 1, 0);
                trainingSet(1, 1, 0, 0, 0);
                trainingSet(1, 1, 0, 1, 0);
                trainingSet(1, 1, 1, 0, 0);
                trainingSet(1, 1, 1, 1, 1);
            }
        }

        private void trainingSet(double data0, double data1, double data2, double data3, double desiredOutput)
        {
            nn.setInputs(0, data0);
            nn.setInputs(1, data1);
            nn.setInputs(2, data2);
            nn.setInputs(3, data3);
            nn.setDesiredOutput(0, desiredOutput);
            nn.learn();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (hiddenlayers == 0 || epochs == 0)
            {
                MessageBox.Show("Please enter valid numbers for hidden neurons and epochs.");
                return;
            }
            nn.setInputs(0, Convert.ToDouble(textBox1.Text));
            nn.setInputs(1, Convert.ToDouble(textBox2.Text));
            nn.setInputs(2, Convert.ToDouble(textBox3.Text));
            nn.setInputs(3, Convert.ToDouble(textBox4.Text));
            nn.run();
            textBox5.Text = "" + nn.getOuputData(0);
        }

    }
}
