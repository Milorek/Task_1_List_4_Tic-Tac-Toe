namespace Task_1_List_4_Tic_Tac_Toe;

public partial class Form1 : Form
{
    string currentTure = "X";
    static int rows = 3;
    static int cols = 3;
    private List<int> points = Enumerable.Repeat(0,8).ToList();
    bool isWin = false;
    bool vsPlayer  = false;

    
    public Form1()
    {
        InitializeComponent();
        label1.Text = $"Tura: {currentTure}";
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
        vsPlayer = withOtherPlayer;
        panel1.Visible = false;
        tableLayoutPanel1.Visible = true;
        
        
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

        for (var i = 1; i <= rows; i++)
        {
            var label = new Label();
            label.Text = $"{i}";
            label.Dock = DockStyle.Fill;
            tableLayoutPanel2.Controls.Add(label, 0, i);
        }
        
        
        
        for (var i = 0; i < rows * cols; i++)
        {
            var button = new Button();
            button.Text = "";
            button.Name = "button" + (i + 1);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0);
            button.Click += ButtonClickVsPlayer;
            tableLayoutPanel2.Controls.Add(button);

        }
        
        
    }

    private bool CheckWin()
    {
        return points.Any(point => point == 15 || point == 6);

    }

    private void PCMove()
    {
        int pos = 0;
        int pCWinScore = 6 - 2;
        int playerWinScore = 15 - 5;
        Control c;
        // PC can win
        if (points.Any(point => point == pCWinScore))
        {
            pos = points.IndexOf(points.First(point => point == pCWinScore));
            for (int i = 0; i < 3; i++)
            {
                int col = pos -2;
                int row = i + 1;

                if (pos < 3)
                {
                    col = i + 1;
                    row = pos + 1;
                }
                
                if (pos == 6)
                {
                    col = i + 1;
                    row = col;

                }
                else if (pos == 7)
                {
                    row = i + 1;
                    col = 4 - row;
                }
                
                c = tableLayoutPanel2.GetControlFromPosition(col, row);
                
                if (c is Button button && button.Text == "")
                {
                    button.Text = "O";
                    AddPoint(button);
                    TableLayoutPanelCellPosition position = tableLayoutPanel2.GetPositionFromControl(button);
                    string move = $"{currentTure}: K: {position.Column} W: {position.Row}\n";
                    richTextBox1.Text += move;
                    break;
                }
                
            }
        }
        else if (points.Any(point => point == playerWinScore))
        {
            pos = points.IndexOf(points.First(point => point == playerWinScore));
            for (int i = 0; i < 3; i++)
            {
                int col = i + 1;
                int row = pos - 2;

                if (pos < 3)
                {
                    col = i + 1;
                    row = pos + 1;
                }
                
                if (pos == 6)
                {
                    col = i + 1;
                    row = col;

                }
                else if (pos == 7)
                {
                    row = i + 1;
                    col = 4 - row;
                }
                
                c = tableLayoutPanel2.GetControlFromPosition(col, row);
                
                if (c is Button button && button.Text == "")
                {
                    button.Text = "O";
                    AddPoint(button);
                    TableLayoutPanelCellPosition position = tableLayoutPanel2.GetPositionFromControl(button);
                    string move = $"{currentTure}: K: {position.Column} W: {position.Row}\n";
                    richTextBox1.Text += move;
                    break;
                }
            }
        }
        else
        {
            while (true)
            {
                Random random = new Random();
                c = tableLayoutPanel2.GetControlFromPosition(random.Next(1, rows), random.Next(1, cols));
                if (c is Button button && button.Text == "")
                {
                    button.Text = "O";
                    AddPoint(button);
                    TableLayoutPanelCellPosition position = tableLayoutPanel2.GetPositionFromControl(button);
                    string move = $"{currentTure}: K: {position.Column} W: {position.Row}\n";
                    richTextBox1.Text += move;
                    break;
                }
            }
        }
        
        
    }

    private bool isTie()
    {
        return !points.Any(point => point != 12 && point != 9);
    }
    
    private void AddPoint(Button button)
    {
        TableLayoutPanelCellPosition position = tableLayoutPanel2.GetPositionFromControl(button);
        points[0 + position.Row- 1] += button.Text == "X" ? 5 : 2;
        points[3 + position.Column - 1] += button.Text == "X" ? 5 : 2;
        if(position.Row - 1 == position.Column - 1)
            points[6] += button.Text == "X" ? 5 : 2;
        if(position.Row - 1 + position.Column - 1 == 2)
            points[7] += button.Text == "X" ? 5 : 2;
    }
    
    private void ButtonClickVsPlayer(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (button.Text != "" || isWin) return;
        if (!vsPlayer && currentTure == "O") return;
        button.Text = currentTure;
        
        AddPoint(button);
        

        
        
        
        TableLayoutPanelCellPosition position = tableLayoutPanel2.GetPositionFromControl(button);
        string move = $"{currentTure}: K: {position.Column} W: {position.Row}\n";
        richTextBox1.Text += move;
        
        
        if (CheckWin())
        {
            string win = $"{currentTure} Wygrywa!";
            label1.Text = win;
            isWin =  true;
            richTextBox1.Text += win;
            return;
        }

        if (isTie())
        {
            label1.Text = "REMIS";
            isWin = true;
            richTextBox1.Text += "REMIS";
            return;
        }
        
        
        currentTure = currentTure == "X" ? "O" : "X";
        if (!vsPlayer)
        {
            label1.Text = $"Tura: {currentTure}";
            PCMove();
            currentTure = "X";
            
            if (CheckWin())
            {
                string win = $"{currentTure} Wygrywa!";
                label1.Text = win;
                isWin =  true;
                richTextBox1.Text += win;
                return;
            }
            if (isTie())
            {
                label1.Text = "REMIS";
                isWin = true;
                richTextBox1.Text += "REMIS";
                return;
            }
        }
        label1.Text = $"Tura: {currentTure}";
    }
    
}