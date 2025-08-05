
// MainForm.Designer.cs
using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace ProxyClient
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtUuid;
        private TextBox txtLog;
        private Button btnCopyLog;
        private Button btnClearLog;
        private Button btnHide;
        private NotifyIcon notifyIcon;
        private Label lblClose;

        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem menuItemShow;
        private ToolStripMenuItem menuItemExit;
        private Label label1;
        private Button copy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
                notifyIcon?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            txtUuid = new TextBox();
            txtLog = new TextBox();
            btnCopyLog = new Button();
            btnClearLog = new Button();
            btnHide = new Button();
            notifyIcon = new NotifyIcon(components);
            contextMenuStrip = new ContextMenuStrip(components);
            menuItemShow = new ToolStripMenuItem();
            menuItemExit = new ToolStripMenuItem();
            toolStripSeparatorFirst = new ToolStripSeparator();
            toolStripMenuItemAbout = new ToolStripMenuItem();
            toolStripMenuItemAutoStart = new ToolStripMenuItem();
            label1 = new Label();
            copy = new Button();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // txtUuid
            // 
            txtUuid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUuid.BackColor = SystemColors.ActiveCaptionText;
            txtUuid.BorderStyle = BorderStyle.FixedSingle;
            txtUuid.CausesValidation = false;
            txtUuid.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUuid.ForeColor = Color.Lime;
            txtUuid.Location = new Point(52, 18);
            txtUuid.Name = "txtUuid";
            txtUuid.ReadOnly = true;
            txtUuid.ShortcutsEnabled = false;
            txtUuid.Size = new Size(230, 27);
            txtUuid.TabIndex = 1;
            txtUuid.TextAlign = HorizontalAlignment.Center;
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.BackColor = Color.Black;
            txtLog.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(12, 58);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(383, 146);
            txtLog.TabIndex = 3;
            txtLog.WordWrap = false;
            // 
            // btnCopyLog
            // 
            btnCopyLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCopyLog.Location = new Point(12, 215);
            btnCopyLog.Name = "btnCopyLog";
            btnCopyLog.Size = new Size(110, 34);
            btnCopyLog.TabIndex = 4;
            btnCopyLog.Text = "复制日志";
            btnCopyLog.UseVisualStyleBackColor = true;
            btnCopyLog.Click += BtnCopyLog_Click;
            // 
            // btnClearLog
            // 
            btnClearLog.Anchor = AnchorStyles.Bottom;
            btnClearLog.Location = new Point(147, 215);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(110, 34);
            btnClearLog.TabIndex = 5;
            btnClearLog.Text = "清空日志";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += BtnClearLog_Click;
            // 
            // btnHide
            // 
            btnHide.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHide.Location = new Point(285, 215);
            btnHide.Name = "btnHide";
            btnHide.Size = new Size(110, 34);
            btnHide.TabIndex = 6;
            btnHide.Text = "隐藏程序";
            btnHide.UseVisualStyleBackColor = true;
            btnHide.Click += BtnHide_Click;
            // 
            // notifyIcon
            // 
            notifyIcon.ContextMenuStrip = contextMenuStrip;
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "中策云 - 机器人客服代理";
            notifyIcon.Visible = true;
            notifyIcon.DoubleClick += NotifyIcon_DoubleClick;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { menuItemShow, menuItemExit, toolStripSeparatorFirst, toolStripMenuItemAbout, toolStripMenuItemAutoStart });
            contextMenuStrip.Name = "contextMenuStrip1";
            contextMenuStrip.Size = new Size(125, 98);
            // 
            // menuItemShow
            // 
            menuItemShow.Image = Properties.Resources.show;
            menuItemShow.Name = "menuItemShow";
            menuItemShow.Size = new Size(124, 22);
            menuItemShow.Text = "显示程序";
            menuItemShow.Click += menuItemShow_Click;
            // 
            // menuItemExit
            // 
            menuItemExit.Image = Properties.Resources.exit;
            menuItemExit.Name = "menuItemExit";
            menuItemExit.Size = new Size(124, 22);
            menuItemExit.Text = "退出程序";
            menuItemExit.Click += menuItemExit_Click;
            // 
            // toolStripSeparatorFirst
            // 
            toolStripSeparatorFirst.Name = "toolStripSeparatorFirst";
            toolStripSeparatorFirst.Size = new Size(121, 6);
            // 
            // toolStripMenuItemAbout
            // 
            toolStripMenuItemAbout.Image = Properties.Resources.about;
            toolStripMenuItemAbout.Name = "toolStripMenuItemAbout";
            toolStripMenuItemAbout.Size = new Size(124, 22);
            toolStripMenuItemAbout.Text = "关于我们";
            toolStripMenuItemAbout.Click += toolStripMenuItemAbout_Click;
            // 
            // toolStripMenuItemAutoStart
            // 
            toolStripMenuItemAutoStart.Image = Properties.Resources.startup;
            toolStripMenuItemAutoStart.Name = "toolStripMenuItemAutoStart";
            toolStripMenuItemAutoStart.Size = new Size(124, 22);
            toolStripMenuItemAutoStart.Text = "开机启动";
            toolStripMenuItemAutoStart.Click += toolStripMenuItemAutoStart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 23);
            label1.Name = "label1";
            label1.Size = new Size(32, 17);
            label1.TabIndex = 7;
            label1.Text = "标识";
            // 
            // copy
            // 
            copy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            copy.Location = new Point(287, 16);
            copy.Name = "copy";
            copy.Size = new Size(71, 30);
            copy.TabIndex = 8;
            copy.Text = "复制标识";
            copy.UseVisualStyleBackColor = true;
            copy.Click += BtnCopyUuid_Click;
            // 
            // MainForm
            // 
            ClientSize = new Size(407, 261);
            Controls.Add(copy);
            Controls.Add(label1);
            Controls.Add(txtUuid);
            Controls.Add(txtLog);
            Controls.Add(btnCopyLog);
            Controls.Add(btnClearLog);
            Controls.Add(btnHide);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(420, 300);
            Name = "MainForm";
            Text = "中策云 - 机器人客服代理";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        private ToolStripSeparator toolStripSeparatorFirst;
        private ToolStripMenuItem toolStripMenuItemAbout;
        private ToolStripMenuItem toolStripMenuItemAutoStart;
        private Controls.StatusDot statusDot1;
    }
}
