using System;
using System.Windows.Forms;

namespace Template;

public partial class Form1 : Form
{
    // Declare your controls and variables here
    private TextBox inputBox;
    private Button actionButton;
    private Label outputLabel;

    public Form1()
    {
        // Initliaze form window
        InitializeForm(); // 
    }

    private void InitializeForm()
    {
        // Set up the form (main window)
        this.Text = "Simple Form Example";
        this.Width = 400;
        this.Height = 200;

        // create a text input box
        inputBox = new TextBox();
        inputBox.Left = 20;
        inputBox.Top = 20;
        inputBox.Width = 200;

        // create a button
        actionButton = new Button();
        actionButton.Text = "Click Me !";
        actionButton.Left = 240;
        actionButton.Top = 20;
        actionButton.Click += ActionButton_Click;

        // reate a label to display output
        outputLabel = new Label();
        outputLabel.Text = "Output will appear here...";
        outputLabel.Left = 20;
        outputLabel.Top = 70;
        outputLabel.Width = 300;

        // add controls to the form
        this.Controls.Add(inputBox);
        this.Controls.Add(actionButton);
        this.Controls.Add(outputLabel);
    }

    // <summary>
    // This method runs when the button is clicked
    // </summary>
    private void ActionButton_Click(object sender, EventArgs e)
    {
        // Get text from input box and display it in the label
        string userInput = inputBox.Text;
        // Show it in label 
        outputLabel.Text = "You entered: " + userInput;

        // Optionally, also show a message box
        MessageBox.Show("Button clicked! You entered: " + userInput);
    }
}
