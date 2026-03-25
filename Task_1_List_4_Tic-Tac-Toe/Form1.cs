namespace Task_1_List_4_Tic_Tac_Toe;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }


    private void button1_Click(object sender, EventArgs e)
    {
        StartGame(true);
    }
    
    private void button2_Click(object sender, EventArgs e)
    {
        StartGame(false);
    }



    void StartGame(bool withOtherPlayer)
    {
        panel1.Visible = false;
        tableLayoutPanel1.Visible = true;
        int rows = 10;
        int cols = 6;
        
        tableLayoutPanel2.ColumnStyles.Clear();
        tableLayoutPanel2.RowStyles.Clear();
        tableLayoutPanel2.BorderStyle = BorderStyle.FixedSingle;
        tableLayoutPanel2.ColumnCount = cols + 1;
        tableLayoutPanel2.RowCount = rows + 1;
        tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        
        
        for (int i = 0; i < cols; i++)
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cols));
        
        for (int i = 0; i < rows; i++)
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
        
        Label emptyLabel = new Label();
        tableLayoutPanel2.Controls.Add(emptyLabel);
        
        for (int i = 1; i <= cols; i++)
        {
            Label label =  new Label();
            label.Text = $"{i}";
            label.Dock = DockStyle.Fill;
            tableLayoutPanel2.Controls.Add(label, i,0);
        }

        for (int i = 1; i <= rows; i++)
        {
            Label label = new Label();
            label.Text = $"{i}";
            label.Dock = DockStyle.Fill;
            tableLayoutPanel2.Controls.Add(label, 0, i);
        }
        
        
        
        for (int i = 0; i < rows * cols; i++)
        {
            Button button = new Button();
            button.Text = "";
            button.Name = "button" + (i + 1);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0);

            tableLayoutPanel2.Controls.Add(button);

        }
        
        
    }

    
}