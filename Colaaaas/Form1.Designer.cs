namespace Colaaaas
{
  partial class Form1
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
      this.BtnCrear_Click = new System.Windows.Forms.Button();
      this.BtnEncolar_Click = new System.Windows.Forms.Button();
      this.BtnDesencolar_Click = new System.Windows.Forms.Button();
      this.BtnPeek_Click = new System.Windows.Forms.Button();
      this.lstCola = new System.Windows.Forms.ListBox();
      this.txtElemento = new System.Windows.Forms.TextBox();
      this.lblResultado = new System.Windows.Forms.Label();
      this.lblInfo = new System.Windows.Forms.Label();
      this.txtTamaño = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.label4 = new System.Windows.Forms.Label();
      this.label5 = new System.Windows.Forms.Label();
      this.SuspendLayout();
      // 
      // BtnCrear_Click
      // 
      this.BtnCrear_Click.Location = new System.Drawing.Point(322, 109);
      this.BtnCrear_Click.Name = "BtnCrear_Click";
      this.BtnCrear_Click.Size = new System.Drawing.Size(75, 23);
      this.BtnCrear_Click.TabIndex = 0;
      this.BtnCrear_Click.Text = "Crear Cola";
      this.BtnCrear_Click.UseVisualStyleBackColor = true;
      this.BtnCrear_Click.Click += new System.EventHandler(this.BtnCrear_Click_Click);
      // 
      // BtnEncolar_Click
      // 
      this.BtnEncolar_Click.Location = new System.Drawing.Point(322, 138);
      this.BtnEncolar_Click.Name = "BtnEncolar_Click";
      this.BtnEncolar_Click.Size = new System.Drawing.Size(75, 23);
      this.BtnEncolar_Click.TabIndex = 1;
      this.BtnEncolar_Click.Text = "Encolar";
      this.BtnEncolar_Click.UseVisualStyleBackColor = true;
      this.BtnEncolar_Click.Click += new System.EventHandler(this.BtnEncolar_Click_Click);
      // 
      // BtnDesencolar_Click
      // 
      this.BtnDesencolar_Click.Location = new System.Drawing.Point(322, 167);
      this.BtnDesencolar_Click.Name = "BtnDesencolar_Click";
      this.BtnDesencolar_Click.Size = new System.Drawing.Size(75, 23);
      this.BtnDesencolar_Click.TabIndex = 2;
      this.BtnDesencolar_Click.Text = "Desencolar";
      this.BtnDesencolar_Click.UseVisualStyleBackColor = true;
      this.BtnDesencolar_Click.Click += new System.EventHandler(this.BtnDesencolar_Click_Click);
      // 
      // BtnPeek_Click
      // 
      this.BtnPeek_Click.Location = new System.Drawing.Point(322, 196);
      this.BtnPeek_Click.Name = "BtnPeek_Click";
      this.BtnPeek_Click.Size = new System.Drawing.Size(75, 23);
      this.BtnPeek_Click.TabIndex = 3;
      this.BtnPeek_Click.Text = "Peek";
      this.BtnPeek_Click.UseVisualStyleBackColor = true;
      this.BtnPeek_Click.Click += new System.EventHandler(this.BtnPeek_Click_Click);
      // 
      // lstCola
      // 
      this.lstCola.FormattingEnabled = true;
      this.lstCola.Location = new System.Drawing.Point(277, 317);
      this.lstCola.Name = "lstCola";
      this.lstCola.Size = new System.Drawing.Size(120, 95);
      this.lstCola.TabIndex = 4;
      // 
      // txtElemento
      // 
      this.txtElemento.Location = new System.Drawing.Point(153, 170);
      this.txtElemento.Name = "txtElemento";
      this.txtElemento.Size = new System.Drawing.Size(100, 20);
      this.txtElemento.TabIndex = 5;
      // 
      // lblResultado
      // 
      this.lblResultado.AutoSize = true;
      this.lblResultado.Location = new System.Drawing.Point(150, 224);
      this.lblResultado.Name = "lblResultado";
      this.lblResultado.Size = new System.Drawing.Size(17, 13);
      this.lblResultado.TabIndex = 6;
      this.lblResultado.Text = "\"\"";
      this.lblResultado.Click += new System.EventHandler(this.lblResultado_Click);
      // 
      // lblInfo
      // 
      this.lblInfo.AutoSize = true;
      this.lblInfo.Location = new System.Drawing.Point(150, 259);
      this.lblInfo.Name = "lblInfo";
      this.lblInfo.Size = new System.Drawing.Size(17, 13);
      this.lblInfo.TabIndex = 7;
      this.lblInfo.Text = "\"\"";
      this.lblInfo.Click += new System.EventHandler(this.lblInfo_Click);
      // 
      // txtTamaño
      // 
      this.txtTamaño.Location = new System.Drawing.Point(153, 123);
      this.txtTamaño.Name = "txtTamaño";
      this.txtTamaño.Size = new System.Drawing.Size(100, 20);
      this.txtTamaño.TabIndex = 8;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(40, 128);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(98, 13);
      this.label1.TabIndex = 9;
      this.label1.Text = "Tamaño de la cola:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(84, 173);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(54, 13);
      this.label2.TabIndex = 10;
      this.label2.Text = "Elemento:";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(133, 317);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(120, 13);
      this.label3.TabIndex = 11;
      this.label3.Text = "Visualizacion de la cola:";
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(80, 224);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(58, 13);
      this.label4.TabIndex = 12;
      this.label4.Text = "Resultado:";
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(95, 259);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(43, 13);
      this.label5.TabIndex = 13;
      this.label5.Text = "Estado:";
      this.label5.Click += new System.EventHandler(this.label5_Click);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 450);
      this.Controls.Add(this.label5);
      this.Controls.Add(this.label4);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.txtTamaño);
      this.Controls.Add(this.lblInfo);
      this.Controls.Add(this.lblResultado);
      this.Controls.Add(this.txtElemento);
      this.Controls.Add(this.lstCola);
      this.Controls.Add(this.BtnPeek_Click);
      this.Controls.Add(this.BtnDesencolar_Click);
      this.Controls.Add(this.BtnEncolar_Click);
      this.Controls.Add(this.BtnCrear_Click);
      this.Name = "Form1";
      this.Text = "Form1";
      this.Load += new System.EventHandler(this.Form1_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button BtnCrear_Click;
    private System.Windows.Forms.Button BtnEncolar_Click;
    private System.Windows.Forms.Button BtnDesencolar_Click;
    private System.Windows.Forms.Button BtnPeek_Click;
    private System.Windows.Forms.ListBox lstCola;
    private System.Windows.Forms.TextBox txtElemento;
    private System.Windows.Forms.Label lblResultado;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.TextBox txtTamaño;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
  }
}

