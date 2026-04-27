namespace ProjectContainerShip
{
    partial class FormContainerShip
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxContainerShip = new PictureBox();
            buttonCreateContainerShip = new Button();
            buttonLeft = new Button();
            buttonRight = new Button();
            buttonDown = new Button();
            buttonUp = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxContainerShip).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxContainerShip
            // 
            pictureBoxContainerShip.Dock = DockStyle.Fill;
            pictureBoxContainerShip.Location = new Point(0, 0);
            pictureBoxContainerShip.Name = "pictureBoxContainerShip";
            pictureBoxContainerShip.Size = new Size(1256, 529);
            pictureBoxContainerShip.TabIndex = 0;
            pictureBoxContainerShip.TabStop = false;
            // 
            // buttonCreateContainerShip
            // 
            buttonCreateContainerShip.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreateContainerShip.Location = new Point(12, 457);
            buttonCreateContainerShip.Name = "buttonCreateContainerShip";
            buttonCreateContainerShip.Size = new Size(150, 46);
            buttonCreateContainerShip.TabIndex = 1;
            buttonCreateContainerShip.Text = "Создать";
            buttonCreateContainerShip.UseVisualStyleBackColor = true;
            buttonCreateContainerShip.Click += ButtonCreateContainerShip_Click;
            // 
            // buttonLeft
            // 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackgroundImage = Properties.Resources.arrowLeft;
            buttonLeft.BackgroundImageLayout = ImageLayout.Stretch;
            buttonLeft.Location = new Point(1007, 442);
            buttonLeft.Name = "buttonLeft";
            buttonLeft.Size = new Size(60, 60);
            buttonLeft.TabIndex = 2;
            buttonLeft.UseVisualStyleBackColor = true;
            buttonLeft.Click += ButtonMove_Click;
            // 
            // buttonRight
            // 
            buttonRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRight.BackgroundImage = Properties.Resources.arrowRight;
            buttonRight.BackgroundImageLayout = ImageLayout.Stretch;
            buttonRight.Location = new Point(1139, 442);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(60, 60);
            buttonRight.TabIndex = 3;
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += ButtonMove_Click;
            // 
            // buttonDown
            // 
            buttonDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDown.BackgroundImage = Properties.Resources.arrowDown;
            buttonDown.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDown.Location = new Point(1073, 442);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new Size(60, 60);
            buttonDown.TabIndex = 4;
            buttonDown.UseVisualStyleBackColor = true;
            buttonDown.Click += ButtonMove_Click;
            // 
            // buttonUp
            // 
            buttonUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUp.BackgroundImage = Properties.Resources.arrowUp;
            buttonUp.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUp.Location = new Point(1073, 376);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new Size(60, 60);
            buttonUp.TabIndex = 5;
            buttonUp.UseVisualStyleBackColor = true;
            buttonUp.Click += ButtonMove_Click;
            // 
            // FormContainerShip
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1256, 529);
            Controls.Add(buttonUp);
            Controls.Add(buttonDown);
            Controls.Add(buttonRight);
            Controls.Add(buttonLeft);
            Controls.Add(buttonCreateContainerShip);
            Controls.Add(pictureBoxContainerShip);
            Name = "FormContainerShip";
            Text = "Контейнеровоз";
            ((System.ComponentModel.ISupportInitialize)pictureBoxContainerShip).EndInit();
            ResumeLayout(false);
        }



        #endregion

        private PictureBox pictureBoxContainerShip;
        private Button buttonCreateContainerShip;
        private Button buttonLeft;
        private Button buttonRight;
        private Button buttonDown;
        private Button buttonUp;
    }
}