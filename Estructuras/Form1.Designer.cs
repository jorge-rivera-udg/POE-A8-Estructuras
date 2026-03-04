namespace Estructuras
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPila = new System.Windows.Forms.TabPage();
            this.lbPila = new System.Windows.Forms.ListBox();
            this.btnPilaClear = new System.Windows.Forms.Button();
            this.btnPilaPeek = new System.Windows.Forms.Button();
            this.btnPop = new System.Windows.Forms.Button();
            this.btnPush = new System.Windows.Forms.Button();
            this.tabFila = new System.Windows.Forms.TabPage();
            this.lbFila = new System.Windows.Forms.ListBox();
            this.btnFilaClear = new System.Windows.Forms.Button();
            this.btnFilaPeek = new System.Windows.Forms.Button();
            this.btnDequeue = new System.Windows.Forms.Button();
            this.btnEnqueue = new System.Windows.Forms.Button();
            this.tabLista = new System.Windows.Forms.TabPage();
            this.lbLista = new System.Windows.Forms.ListBox();
            this.btnListaClear = new System.Windows.Forms.Button();
            this.btnRemoveLast = new System.Windows.Forms.Button();
            this.btnRemoveFirst = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnAddLast = new System.Windows.Forms.Button();
            this.btnAddFirst = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtPonderacion = new System.Windows.Forms.TextBox();
            this.btnCrearTarea = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPila.SuspendLayout();
            this.tabFila.SuspendLayout();
            this.tabLista.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPila);
            this.tabControl1.Controls.Add(this.tabFila);
            this.tabControl1.Controls.Add(this.tabLista);
            this.tabControl1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(286, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(382, 388);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPila
            // 
            this.tabPila.Controls.Add(this.lbPila);
            this.tabPila.Controls.Add(this.btnPilaClear);
            this.tabPila.Controls.Add(this.btnPilaPeek);
            this.tabPila.Controls.Add(this.btnPop);
            this.tabPila.Controls.Add(this.btnPush);
            this.tabPila.Location = new System.Drawing.Point(4, 27);
            this.tabPila.Name = "tabPila";
            this.tabPila.Padding = new System.Windows.Forms.Padding(3);
            this.tabPila.Size = new System.Drawing.Size(374, 357);
            this.tabPila.TabIndex = 1;
            this.tabPila.Text = "Pila";
            this.tabPila.UseVisualStyleBackColor = true;
            // 
            // lbPila
            // 
            this.lbPila.FormattingEnabled = true;
            this.lbPila.ItemHeight = 18;
            this.lbPila.Location = new System.Drawing.Point(14, 64);
            this.lbPila.Name = "lbPila";
            this.lbPila.Size = new System.Drawing.Size(347, 274);
            this.lbPila.TabIndex = 10;
            // 
            // btnPilaClear
            // 
            this.btnPilaClear.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPilaClear.Location = new System.Drawing.Point(287, 17);
            this.btnPilaClear.Name = "btnPilaClear";
            this.btnPilaClear.Size = new System.Drawing.Size(75, 23);
            this.btnPilaClear.TabIndex = 9;
            this.btnPilaClear.Text = "CLEAR";
            this.btnPilaClear.UseVisualStyleBackColor = true;
            this.btnPilaClear.Click += new System.EventHandler(this.btnPilaClear_Click);
            // 
            // btnPilaPeek
            // 
            this.btnPilaPeek.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPilaPeek.Location = new System.Drawing.Point(195, 17);
            this.btnPilaPeek.Name = "btnPilaPeek";
            this.btnPilaPeek.Size = new System.Drawing.Size(75, 23);
            this.btnPilaPeek.TabIndex = 8;
            this.btnPilaPeek.Text = "PEEK";
            this.btnPilaPeek.UseVisualStyleBackColor = true;
            this.btnPilaPeek.Click += new System.EventHandler(this.btnPilaPeek_Click);
            // 
            // btnPop
            // 
            this.btnPop.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPop.Location = new System.Drawing.Point(105, 17);
            this.btnPop.Name = "btnPop";
            this.btnPop.Size = new System.Drawing.Size(75, 23);
            this.btnPop.TabIndex = 7;
            this.btnPop.Text = "POP";
            this.btnPop.UseVisualStyleBackColor = true;
            this.btnPop.Click += new System.EventHandler(this.btnPop_Click);
            // 
            // btnPush
            // 
            this.btnPush.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPush.Location = new System.Drawing.Point(14, 17);
            this.btnPush.Name = "btnPush";
            this.btnPush.Size = new System.Drawing.Size(75, 23);
            this.btnPush.TabIndex = 6;
            this.btnPush.Text = "PUSH";
            this.btnPush.UseVisualStyleBackColor = true;
            this.btnPush.Click += new System.EventHandler(this.btnPush_Click);
            // 
            // tabFila
            // 
            this.tabFila.Controls.Add(this.lbFila);
            this.tabFila.Controls.Add(this.btnFilaClear);
            this.tabFila.Controls.Add(this.btnFilaPeek);
            this.tabFila.Controls.Add(this.btnDequeue);
            this.tabFila.Controls.Add(this.btnEnqueue);
            this.tabFila.Location = new System.Drawing.Point(4, 27);
            this.tabFila.Name = "tabFila";
            this.tabFila.Padding = new System.Windows.Forms.Padding(3);
            this.tabFila.Size = new System.Drawing.Size(374, 357);
            this.tabFila.TabIndex = 0;
            this.tabFila.Text = "Fila";
            this.tabFila.UseVisualStyleBackColor = true;
            // 
            // lbFila
            // 
            this.lbFila.FormattingEnabled = true;
            this.lbFila.ItemHeight = 18;
            this.lbFila.Location = new System.Drawing.Point(6, 59);
            this.lbFila.Name = "lbFila";
            this.lbFila.Size = new System.Drawing.Size(362, 292);
            this.lbFila.TabIndex = 5;
            // 
            // btnFilaClear
            // 
            this.btnFilaClear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilaClear.Location = new System.Drawing.Point(293, 17);
            this.btnFilaClear.Name = "btnFilaClear";
            this.btnFilaClear.Size = new System.Drawing.Size(75, 23);
            this.btnFilaClear.TabIndex = 4;
            this.btnFilaClear.Text = "CLEAR";
            this.btnFilaClear.UseVisualStyleBackColor = true;
            this.btnFilaClear.Click += new System.EventHandler(this.btnFilaClear_Click);
            // 
            // btnFilaPeek
            // 
            this.btnFilaPeek.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilaPeek.Location = new System.Drawing.Point(212, 17);
            this.btnFilaPeek.Name = "btnFilaPeek";
            this.btnFilaPeek.Size = new System.Drawing.Size(75, 23);
            this.btnFilaPeek.TabIndex = 3;
            this.btnFilaPeek.Text = "PEEK";
            this.btnFilaPeek.UseVisualStyleBackColor = true;
            this.btnFilaPeek.Click += new System.EventHandler(this.btnFilaPeek_Click);
            // 
            // btnDequeue
            // 
            this.btnDequeue.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDequeue.Location = new System.Drawing.Point(115, 17);
            this.btnDequeue.Name = "btnDequeue";
            this.btnDequeue.Size = new System.Drawing.Size(91, 23);
            this.btnDequeue.TabIndex = 2;
            this.btnDequeue.Text = "DEQUEUE";
            this.btnDequeue.UseVisualStyleBackColor = true;
            this.btnDequeue.Click += new System.EventHandler(this.btnDequeue_Click);
            // 
            // btnEnqueue
            // 
            this.btnEnqueue.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnqueue.Location = new System.Drawing.Point(6, 17);
            this.btnEnqueue.Name = "btnEnqueue";
            this.btnEnqueue.Size = new System.Drawing.Size(103, 23);
            this.btnEnqueue.TabIndex = 1;
            this.btnEnqueue.Text = "ENQUEUE";
            this.btnEnqueue.UseVisualStyleBackColor = true;
            this.btnEnqueue.Click += new System.EventHandler(this.btnEnqueue_Click);
            // 
            // tabLista
            // 
            this.tabLista.Controls.Add(this.lbLista);
            this.tabLista.Controls.Add(this.btnListaClear);
            this.tabLista.Controls.Add(this.btnRemoveLast);
            this.tabLista.Controls.Add(this.btnRemoveFirst);
            this.tabLista.Controls.Add(this.btnLast);
            this.tabLista.Controls.Add(this.btnFirst);
            this.tabLista.Controls.Add(this.btnAddLast);
            this.tabLista.Controls.Add(this.btnAddFirst);
            this.tabLista.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabLista.Location = new System.Drawing.Point(4, 27);
            this.tabLista.Name = "tabLista";
            this.tabLista.Size = new System.Drawing.Size(374, 357);
            this.tabLista.TabIndex = 2;
            this.tabLista.Text = "Lista";
            this.tabLista.UseVisualStyleBackColor = true;
            // 
            // lbLista
            // 
            this.lbLista.FormattingEnabled = true;
            this.lbLista.ItemHeight = 18;
            this.lbLista.Location = new System.Drawing.Point(15, 93);
            this.lbLista.Name = "lbLista";
            this.lbLista.Size = new System.Drawing.Size(343, 238);
            this.lbLista.TabIndex = 14;
            // 
            // btnListaClear
            // 
            this.btnListaClear.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListaClear.Location = new System.Drawing.Point(273, 49);
            this.btnListaClear.Name = "btnListaClear";
            this.btnListaClear.Size = new System.Drawing.Size(86, 23);
            this.btnListaClear.TabIndex = 13;
            this.btnListaClear.Text = "Clear";
            this.btnListaClear.UseVisualStyleBackColor = true;
            this.btnListaClear.Click += new System.EventHandler(this.btnListaClear_Click);
            // 
            // btnRemoveLast
            // 
            this.btnRemoveLast.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveLast.Location = new System.Drawing.Point(145, 49);
            this.btnRemoveLast.Name = "btnRemoveLast";
            this.btnRemoveLast.Size = new System.Drawing.Size(108, 23);
            this.btnRemoveLast.TabIndex = 12;
            this.btnRemoveLast.Text = "Remove last";
            this.btnRemoveLast.UseVisualStyleBackColor = true;
            this.btnRemoveLast.Click += new System.EventHandler(this.btnRemoveLast_Click);
            // 
            // btnRemoveFirst
            // 
            this.btnRemoveFirst.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveFirst.Location = new System.Drawing.Point(15, 49);
            this.btnRemoveFirst.Name = "btnRemoveFirst";
            this.btnRemoveFirst.Size = new System.Drawing.Size(112, 23);
            this.btnRemoveFirst.TabIndex = 11;
            this.btnRemoveFirst.Text = "Remove first";
            this.btnRemoveFirst.UseVisualStyleBackColor = true;
            this.btnRemoveFirst.Click += new System.EventHandler(this.btnRemoveFirst_Click);
            // 
            // btnLast
            // 
            this.btnLast.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLast.Location = new System.Drawing.Point(298, 12);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(62, 23);
            this.btnLast.TabIndex = 10;
            this.btnLast.Text = "Last";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFirst.Location = new System.Drawing.Point(230, 12);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(62, 23);
            this.btnFirst.TabIndex = 9;
            this.btnFirst.Text = "First";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnAddLast
            // 
            this.btnAddLast.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddLast.Location = new System.Drawing.Point(120, 12);
            this.btnAddLast.Name = "btnAddLast";
            this.btnAddLast.Size = new System.Drawing.Size(101, 23);
            this.btnAddLast.TabIndex = 8;
            this.btnAddLast.Text = "Add last";
            this.btnAddLast.UseVisualStyleBackColor = true;
            this.btnAddLast.Click += new System.EventHandler(this.btnAddLast_Click);
            // 
            // btnAddFirst
            // 
            this.btnAddFirst.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFirst.Location = new System.Drawing.Point(15, 12);
            this.btnAddFirst.Name = "btnAddFirst";
            this.btnAddFirst.Size = new System.Drawing.Size(99, 23);
            this.btnAddFirst.TabIndex = 7;
            this.btnAddFirst.Text = "Add first";
            this.btnAddFirst.UseVisualStyleBackColor = true;
            this.btnAddFirst.Click += new System.EventHandler(this.btnAddFirst_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tarea";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNumero
            // 
            this.txtNumero.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumero.Location = new System.Drawing.Point(158, 84);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(100, 27);
            this.txtNumero.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Numero";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Titulo";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Poderacion";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitulo.Location = new System.Drawing.Point(158, 132);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(100, 27);
            this.txtTitulo.TabIndex = 6;
            // 
            // txtPonderacion
            // 
            this.txtPonderacion.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPonderacion.Location = new System.Drawing.Point(158, 177);
            this.txtPonderacion.Name = "txtPonderacion";
            this.txtPonderacion.Size = new System.Drawing.Size(100, 27);
            this.txtPonderacion.TabIndex = 7;
            // 
            // btnCrearTarea
            // 
            this.btnCrearTarea.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearTarea.Location = new System.Drawing.Point(35, 267);
            this.btnCrearTarea.Name = "btnCrearTarea";
            this.btnCrearTarea.Size = new System.Drawing.Size(223, 41);
            this.btnCrearTarea.TabIndex = 8;
            this.btnCrearTarea.Text = "Crear Tarea";
            this.btnCrearTarea.UseVisualStyleBackColor = true;
            this.btnCrearTarea.Click += new System.EventHandler(this.btnCrearTarea_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 408);
            this.Controls.Add(this.btnCrearTarea);
            this.Controls.Add(this.txtPonderacion);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Estructuras";
            this.tabControl1.ResumeLayout(false);
            this.tabPila.ResumeLayout(false);
            this.tabFila.ResumeLayout(false);
            this.tabLista.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabFila;
        private System.Windows.Forms.TabPage tabPila;
        private System.Windows.Forms.Button btnFilaClear;
        private System.Windows.Forms.Button btnFilaPeek;
        private System.Windows.Forms.Button btnDequeue;
        private System.Windows.Forms.Button btnEnqueue;
        private System.Windows.Forms.Button btnPilaClear;
        private System.Windows.Forms.Button btnPilaPeek;
        private System.Windows.Forms.Button btnPop;
        private System.Windows.Forms.Button btnPush;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtPonderacion;
        private System.Windows.Forms.Button btnCrearTarea;
        private System.Windows.Forms.TabPage tabLista;
        private System.Windows.Forms.Button btnAddFirst;
        private System.Windows.Forms.Button btnListaClear;
        private System.Windows.Forms.Button btnRemoveLast;
        private System.Windows.Forms.Button btnRemoveFirst;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnAddLast;
        private System.Windows.Forms.ListBox lbFila;
        private System.Windows.Forms.ListBox lbPila;
        private System.Windows.Forms.ListBox lbLista;
    }
}

