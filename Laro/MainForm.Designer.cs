/*
 * Created by SharpDevelop.
 * User: CJ
 * Date: 4/24/2026
 * Time: 6:07 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Laro
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button StrtButton;
		private System.Windows.Forms.Button QuitBtn;
		private System.Windows.Forms.Label GmTtl;
		private System.Windows.Forms.Button CrdtsBtn;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.StrtButton = new System.Windows.Forms.Button();
			this.QuitBtn = new System.Windows.Forms.Button();
			this.GmTtl = new System.Windows.Forms.Label();
			this.CrdtsBtn = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// StrtButton
			// 
			this.StrtButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
			| System.Windows.Forms.AnchorStyles.Right)));
			this.StrtButton.Location = new System.Drawing.Point(512, 381);
			this.StrtButton.Name = "StrtButton";
			this.StrtButton.Size = new System.Drawing.Size(376, 90);
			this.StrtButton.TabIndex = 0;
			this.StrtButton.Text = "START";
			this.StrtButton.UseVisualStyleBackColor = true;
			this.StrtButton.Click += new System.EventHandler(this.StrtButtonClick);
			this.StrtButton.MouseLeave += new System.EventHandler(this.StrtButtonMouseLeave);
			this.StrtButton.MouseHover += new System.EventHandler(this.StrtButtonMouseHover);
			// 
			// QuitBtn
			// 
			this.QuitBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
			| System.Windows.Forms.AnchorStyles.Right)));
			this.QuitBtn.Location = new System.Drawing.Point(512, 477);
			this.QuitBtn.Name = "QuitBtn";
			this.QuitBtn.Size = new System.Drawing.Size(376, 89);
			this.QuitBtn.TabIndex = 1;
			this.QuitBtn.Text = "QUIT";
			this.QuitBtn.UseVisualStyleBackColor = true;
			this.QuitBtn.Click += new System.EventHandler(this.QuitBtnClick);
			this.QuitBtn.MouseLeave += new System.EventHandler(this.QuitBtnMouseLeave);
			this.QuitBtn.MouseHover += new System.EventHandler(this.QuitBtnMouseHover);
			// 
			// GmTtl
			// 
			this.GmTtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.GmTtl.Location = new System.Drawing.Point(486, 139);
			this.GmTtl.Name = "GmTtl";
			this.GmTtl.Size = new System.Drawing.Size(439, 139);
			this.GmTtl.TabIndex = 2;
			this.GmTtl.Text = "LLAMOSO";
			this.GmTtl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// CrdtsBtn
			// 
			this.CrdtsBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
			| System.Windows.Forms.AnchorStyles.Right)));
			this.CrdtsBtn.Location = new System.Drawing.Point(512, 572);
			this.CrdtsBtn.Name = "CrdtsBtn";
			this.CrdtsBtn.Size = new System.Drawing.Size(376, 89);
			this.CrdtsBtn.TabIndex = 3;
			this.CrdtsBtn.Text = "CREDITS";
			this.CrdtsBtn.UseVisualStyleBackColor = true;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1369, 667);
			this.Controls.Add(this.CrdtsBtn);
			this.Controls.Add(this.GmTtl);
			this.Controls.Add(this.QuitBtn);
			this.Controls.Add(this.StrtButton);
			this.Name = "MainForm";
			this.Text = "Laro";
			this.Load += new System.EventHandler(this.MainFormLoad);
			this.ResumeLayout(false);

		}
	}
}
