namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            carIDTextBox = new TextBox();
            carLabel = new Label();
            manuLabel = new Label();
            manuTextBox = new TextBox();
            modelTextBox = new TextBox();
            modelLabel = new Label();
            createButton = new Button();
            sJsonButton = new Button();
            dJsonButton = new Button();
            sXamlButton = new Button();
            dXamlButton = new Button();
            SuspendLayout();
            // 
            // carIDTextBox
            // 
            carIDTextBox.Location = new Point(132, 41);
            carIDTextBox.Name = "carIDTextBox";
            carIDTextBox.Size = new Size(100, 23);
            carIDTextBox.TabIndex = 0;
            // 
            // carLabel
            // 
            carLabel.AutoSize = true;
            carLabel.Location = new Point(66, 49);
            carLabel.Name = "carLabel";
            carLabel.Size = new Size(39, 15);
            carLabel.TabIndex = 1;
            carLabel.Text = "Car ID";
            // 
            // manuLabel
            // 
            manuLabel.AutoSize = true;
            manuLabel.Location = new Point(47, 87);
            manuLabel.Name = "manuLabel";
            manuLabel.Size = new Size(79, 15);
            manuLabel.TabIndex = 2;
            manuLabel.Text = "Manufacturer";
            manuLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // manuTextBox
            // 
            manuTextBox.Location = new Point(132, 79);
            manuTextBox.Name = "manuTextBox";
            manuTextBox.Size = new Size(100, 23);
            manuTextBox.TabIndex = 3;
            // 
            // modelTextBox
            // 
            modelTextBox.Location = new Point(132, 121);
            modelTextBox.Name = "modelTextBox";
            modelTextBox.Size = new Size(100, 23);
            modelTextBox.TabIndex = 4;
            // 
            // modelLabel
            // 
            modelLabel.AutoSize = true;
            modelLabel.Location = new Point(64, 129);
            modelLabel.Name = "modelLabel";
            modelLabel.Size = new Size(41, 15);
            modelLabel.TabIndex = 5;
            modelLabel.Text = "Model";
            modelLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // createButton
            // 
            createButton.Location = new Point(132, 168);
            createButton.Name = "createButton";
            createButton.Size = new Size(75, 23);
            createButton.TabIndex = 6;
            createButton.Text = "Create";
            createButton.UseVisualStyleBackColor = true;
            createButton.Click += createButton_Click;
            // 
            // sJsonButton
            // 
            sJsonButton.Location = new Point(66, 213);
            sJsonButton.Name = "sJsonButton";
            sJsonButton.Size = new Size(98, 23);
            sJsonButton.TabIndex = 7;
            sJsonButton.Text = "Serialize JSON";
            sJsonButton.UseVisualStyleBackColor = true;
            sJsonButton.Click += sJsonButton_Click;
            // 
            // dJsonButton
            // 
            dJsonButton.Location = new Point(185, 213);
            dJsonButton.Name = "dJsonButton";
            dJsonButton.Size = new Size(105, 23);
            dJsonButton.TabIndex = 8;
            dJsonButton.Text = "Deserialize JSON";
            dJsonButton.UseVisualStyleBackColor = true;
            dJsonButton.Click += dJsonButton_Click;
            // 
            // sXamlButton
            // 
            sXamlButton.Location = new Point(66, 259);
            sXamlButton.Name = "sXamlButton";
            sXamlButton.Size = new Size(98, 23);
            sXamlButton.TabIndex = 9;
            sXamlButton.Text = "Serialize XAML";
            sXamlButton.UseVisualStyleBackColor = true;
            sXamlButton.Click += sXamlButton_Click;
            // 
            // dXamlButton
            // 
            dXamlButton.Location = new Point(185, 259);
            dXamlButton.Name = "dXamlButton";
            dXamlButton.RightToLeft = RightToLeft.No;
            dXamlButton.Size = new Size(105, 23);
            dXamlButton.TabIndex = 10;
            dXamlButton.Text = "Deserialize XAML";
            dXamlButton.UseVisualStyleBackColor = true;
            dXamlButton.Click += dXamlButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(353, 335);
            Controls.Add(dXamlButton);
            Controls.Add(sXamlButton);
            Controls.Add(dJsonButton);
            Controls.Add(sJsonButton);
            Controls.Add(createButton);
            Controls.Add(modelLabel);
            Controls.Add(modelTextBox);
            Controls.Add(manuTextBox);
            Controls.Add(manuLabel);
            Controls.Add(carLabel);
            Controls.Add(carIDTextBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox carIDTextBox;
        private Label carLabel;
        private Label manuLabel;
        private TextBox manuTextBox;
        private TextBox modelTextBox;
        private Label modelLabel;
        private Button createButton;
        private Button sJsonButton;
        private Button dJsonButton;
        private Button sXamlButton;
        private Button dXamlButton;
    }
}
