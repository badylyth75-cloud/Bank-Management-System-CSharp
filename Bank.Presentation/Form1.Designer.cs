namespace Bank.Presentation;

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
        lblPersonID = new Label();
        txtFirstName = new TextBox();
        btnAddClient = new Button();
        dgvClients = new DataGridView();
        label1 = new Label();
        txtLastName = new TextBox();
        btnGetClient = new Button();
        btnGetAll = new Button();
        btnCount = new Button();
        btnUpdate = new Button();
        txtEmail = new TextBox();
        txtPhone = new TextBox();
        label3 = new Label();
        label4 = new Label();
        button1 = new Button();
        label2 = new Label();
        txtClientID = new TextBox();
        ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
        SuspendLayout();
        // 
        // lblPersonID
        // 
        lblPersonID.AutoSize = true;
        lblPersonID.Location = new Point(702, 45);
        lblPersonID.Name = "lblPersonID";
        lblPersonID.Size = new Size(79, 20);
        lblPersonID.TabIndex = 0;
        lblPersonID.Text = "الاسم الاول";
        // 
        // txtFirstName
        // 
        txtFirstName.Location = new Point(571, 42);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new Size(125, 27);
        txtFirstName.TabIndex = 1;
        txtFirstName.TextChanged += txtPersonID_TextChanged;
        // 
        // btnAddClient
        // 
        btnAddClient.Location = new Point(686, 287);
        btnAddClient.Name = "btnAddClient";
        btnAddClient.Size = new Size(94, 29);
        btnAddClient.TabIndex = 2;
        btnAddClient.Text = "اضافة عميل";
        btnAddClient.UseVisualStyleBackColor = true;
        btnAddClient.Click += btnAddClient_Click_1;
        // 
        // dgvClients
        // 
        dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvClients.Location = new Point(12, 193);
        dgvClients.Name = "dgvClients";
        dgvClients.RowHeadersWidth = 51;
        dgvClients.Size = new Size(485, 188);
        dgvClients.TabIndex = 3;
        dgvClients.CellContentClick += dgvClients_CellContentClick;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(481, 42);
        label1.Name = "label1";
        label1.Size = new Size(81, 20);
        label1.TabIndex = 4;
        label1.Text = "الاسم الأخير";
        // 
        // txtLastName
        // 
        txtLastName.Location = new Point(325, 38);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new Size(125, 27);
        txtLastName.TabIndex = 5;
        // 
        // btnGetClient
        // 
        btnGetClient.Location = new Point(531, 287);
        btnGetClient.Name = "btnGetClient";
        btnGetClient.Size = new Size(143, 29);
        btnGetClient.TabIndex = 6;
        btnGetClient.Text = "بحث عن عميل";
        btnGetClient.UseVisualStyleBackColor = true;
        btnGetClient.Click += btnGetClient_Click;
        // 
        // btnGetAll
        // 
        btnGetAll.Location = new Point(261, 387);
        btnGetAll.Name = "btnGetAll";
        btnGetAll.Size = new Size(143, 29);
        btnGetAll.TabIndex = 7;
        btnGetAll.Text = "عرض جميع العملاء";
        btnGetAll.UseVisualStyleBackColor = true;
        btnGetAll.Click += btnGetAll_Click;
        // 
        // btnCount
        // 
        btnCount.Location = new Point(31, 387);
        btnCount.Name = "btnCount";
        btnCount.Size = new Size(170, 29);
        btnCount.TabIndex = 8;
        btnCount.Text = "عدد العملاء النشطين";
        btnCount.UseVisualStyleBackColor = true;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(593, 352);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(170, 29);
        btnUpdate.TabIndex = 9;
        btnUpdate.Text = "تعديل حالة العميل";
        btnUpdate.UseVisualStyleBackColor = true;
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(325, 98);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(125, 27);
        txtEmail.TabIndex = 13;
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(571, 98);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(125, 27);
        txtPhone.TabIndex = 11;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(711, 105);
        label3.Name = "label3";
        label3.Size = new Size(76, 20);
        label3.TabIndex = 10;
        label3.Text = "رقم الهاتف";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(456, 101);
        label4.Name = "label4";
        label4.Size = new Size(109, 20);
        label4.TabIndex = 14;
        label4.Text = "البريد ألالكتروني";
        // 
        // button1
        // 
        button1.Location = new Point(468, 152);
        button1.Name = "button1";
        button1.Size = new Size(94, 29);
        button1.TabIndex = 15;
        button1.Text = "فتح حساب";
        button1.UseVisualStyleBackColor = true;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(686, 221);
        label2.Name = "label2";
        label2.Size = new Size(77, 20);
        label2.TabIndex = 16;
        label2.Text = "رقم العميل";
        // 
        // txtClientID
        // 
        txtClientID.Location = new Point(531, 221);
        txtClientID.Name = "txtClientID";
        txtClientID.Size = new Size(125, 27);
        txtClientID.TabIndex = 17;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(txtClientID);
        Controls.Add(label2);
        Controls.Add(button1);
        Controls.Add(label4);
        Controls.Add(txtEmail);
        Controls.Add(txtPhone);
        Controls.Add(label3);
        Controls.Add(btnUpdate);
        Controls.Add(btnCount);
        Controls.Add(btnGetAll);
        Controls.Add(btnGetClient);
        Controls.Add(txtLastName);
        Controls.Add(label1);
        Controls.Add(dgvClients);
        Controls.Add(btnAddClient);
        Controls.Add(txtFirstName);
        Controls.Add(lblPersonID);
        Name = "Form1";
        Text = "Form1";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblPersonID;
    private TextBox txtFirstName;
    private Button btnAddClient;
    private DataGridView dgvClients;
    private Label label1;
    private TextBox txtLastName;
    private Button btnGetClient;
    private Button btnGetAll;
    private Button btnCount;
    private Button btnUpdate;
    private TextBox txtEmail;
    private TextBox txtPhone;
    private Label label3;
    private Label label4;
    private Button button1;
    private Label label2;
    private TextBox txtClientID;
}
