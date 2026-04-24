/*
 * Created by SharpDevelop.
 * User: CJ
 * Date: 4/24/2026
 * Time: 6:07 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Laro
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void StrtButtonClick(object sender, EventArgs e)
		{
			Form Form1 = new Form1();
			this.Hide();
			Form1.Show();
			
		}
		void QuitBtnClick(object sender, EventArgs e)
		{
			DialogResult quit = MessageBox.Show("Are you sure you want to quit?", "QUIT", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if(quit == DialogResult.Yes)
			{
				Application.Exit();
			}
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			StrtButton.BackColor = Color.GreenYellow;
			QuitBtn.BackColor = Color.Red;
		}
		void StrtButtonMouseHover(object sender, EventArgs e)
		{
			StrtButton.Font = new Font(StrtButton.Font.FontFamily, 20f);
		}
		void StrtButtonMouseLeave(object sender, EventArgs e)
		{
			StrtButton.Font = new Font(StrtButton.Font.FontFamily, 8.25f);
		}
		void QuitBtnMouseHover(object sender, EventArgs e)
		{
			QuitBtn.Font = new Font(QuitBtn.Font.FontFamily, 20f);
		}
		void QuitBtnMouseLeave(object sender, EventArgs e)
		{
			QuitBtn.Font = new Font(QuitBtn.Font.FontFamily, 8.25f);
		}
		
	}
}
