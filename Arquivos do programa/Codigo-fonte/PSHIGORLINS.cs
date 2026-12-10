using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Media;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
[assembly: AssemblyTitle("PSHIGORLINS | Ferramenta de Reparo Geral do Windows")]
[assembly: AssemblyCompany("PSHIGORLINS")]
[assembly: AssemblyProduct("Ferramenta de Reparo Geral do Windows")]
[assembly: AssemblyVersion("6.1.0.0")]
[assembly: AssemblyFileVersion("6.1.0.0")]
[assembly: AssemblyInformationalVersion("6.1")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace PSHIGORLINS {
 static class Program {
  [STAThread] static void Main() {
   Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
   try {
    using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full")) {
     if (key == null || Convert.ToInt32(key.GetValue("Release",0)) < 528040) {
      if (MessageBox.Show("É necessário o .NET Framework 4.8 ou superior. Abrir a página oficial da Microsoft?", "PSHIGORLINS", MessageBoxButtons.YesNo, MessageBoxIcon.Information)==DialogResult.Yes)
       Process.Start("https://dotnet.microsoft.com/pt-br/download/dotnet-framework/net48");
      return;
     }
    }
    if (!new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator)) { MessageBox.Show("Abra como administrador."); return; }
    using (var mutex = new System.Threading.Mutex(false, @"Local\PSHIGORLINSRepair6")) {
     if (!mutex.WaitOne(0)) { MessageBox.Show("A ferramenta já está aberta."); return; }
     try { Application.Run(new MainForm()); } finally { mutex.ReleaseMutex(); }
    }
   } catch(Exception ex) { MessageBox.Show(ex.ToString(), "PSHIGORLINS | Erro de inicialização", MessageBoxButtons.OK, MessageBoxIcon.Error); }
  }
 }
 sealed class MainForm : Form {
  readonly Color bg=ColorTranslator.FromHtml("#0B1220"), surface=ColorTranslator.FromHtml("#162235"), card=ColorTranslator.FromHtml("#213149"), accent=ColorTranslator.FromHtml("#087E9B"), fg=Color.WhiteSmoke, muted=ColorTranslator.FromHtml("#B7C6D9");
  readonly string[] names = { "Ponto de restauração (manual)", "Diagnóstico de hardware e dispositivos", "DISM CheckHealth", "DISM ScanHealth", "DISM RestoreHealth", "SFC /verifyonly", "SFC /scannow", "CHKDSK online (NTFS)", "Limpeza de componentes", "Limpeza conservadora de temporários", "Esvaziar lixeira", "Windows Update (abrir configurações)", "Atualizar aplicativos automaticamente (WinGet)", "Microsoft Store - cache", "Visual C++ 2005 até v14 (manual)", "DirectX June 2010 (manual)", "Limpeza de DNS (ipconfig /flushdns)", "Redefinir Winsock", "Redefinir TCP/IP", "Defender - atualizar assinaturas", "Defender - verificação rápida", "CHKDSK /f (pode agendar reinício)", "Eventos críticos recentes", "Saúde dos discos", "Diagnóstico de rede", "Backup de drivers", "Ativar .NET 3.5", "Defender - verificação completa", "Reparar Windows Update (cache)", "Programas de inicialização", "Processos e memória", "Planos de energia", "Serviços essenciais", "Inventário Visual C++", "Analisar otimização do disco", "Otimizar disco conforme mídia", "Diagnóstico de memória", "Relatório de bateria", "Estado do Defender", "Pontos de restauração existentes", "Backup informativo de rede", "Espaço em disco", "Inventário de hardware e modelos", "Drivers opcionais do Windows", "Placa de vídeo: modelo e drivers", "Processador e chipset: drivers", "Placa-mãe ou notebook: suporte", "Listar drivers instalados", "Consultar atualizações de aplicativos" };
  readonly string[] icons = {"save","computer","inspect","search","repair","inspect","repair","disk","clean","clean","trash","update","up","store","box","game","network","plug","tool","shield","shield","disk","clipboard","disc","antenna","save","box","shield","update","rocket","chart","power","gear","box","search","disk","brain","battery","shield","save","clipboard","chart","computer","update","game","gear","laptop","clipboard","search"};
  readonly string[] cats={"Diagnóstico","Reparos","Atualizações","Bibliotecas","Discos e limpeza","Rede","Segurança","Backup","Desempenho","Drivers e hardware"};
  readonly string[] catIcons={"search","repair","update","box","disk","network","shield","save","power","gear"};
  readonly int[][] groups={new[]{2,3,4,6,23,24,33,39,42},new[]{5,7,14,29},new[]{12,49,13},new[]{15,16,27,34},new[]{8,9,10,11,22,35,36},new[]{17,25,18,19,41},new[]{20,21,28},new[]{1,26,40},new[]{30,31,32,37,38},new[]{43,44,45,46,47,48}};
  readonly int[] order={1,2,3,4,6,23,24,25,26,30,31,32,33,34,39,40,41,42,43,48,49,44,45,46,47,5,7,8,9,10,11,17,18,19,29,12,13,14,15,16,27,20,21,28,35,36,37,38,22};
  readonly HashSet<int> diskTasks=new HashSet<int>{8,22,35,36};
  readonly HashSet<int> changes=new HashSet<int>{1,5,7,9,10,11,12,13,14,15,16,17,18,19,20,22,26,27,29,36,37,38};
  readonly HashSet<int> selected=new HashSet<int>();
  readonly Dictionary<string,Image> imageCache=new Dictionary<string,Image>();
  readonly Dictionary<string,SoundPlayer> soundCache=new Dictionary<string,SoundPlayer>();
  readonly List<Stream> audioStreams=new List<Stream>();
  readonly List<CheckBox> visibleChecks=new List<CheckBox>();
  readonly List<Button> navButtons=new List<Button>();
  readonly string logDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PSHIGORLINS","Logs");
  string logFile, drive; int activeGroup=0; bool busy=false, mute=false, reboot=false; volatile bool stop=false;
  SoundPlayer lastSound; Panel taskScroll; TableLayoutPanel taskGrid, nav, shortcuts; Label title, hint, count, driveNote, status; TextBox output; ComboBox drives; Button start, halt, audio; ProgressBar progress;
  public MainForm() {
   ValidateCatalog();
   Directory.CreateDirectory(logDir); mute=File.Exists(Path.Combine(logDir,"Sons-desativados.flag"));
   Text="PSHIGORLINS | Ferramenta de Reparo Geral do Windows 6.1"; StartPosition=FormStartPosition.CenterScreen; BackColor=bg; ForeColor=fg; Font=new Font("Segoe UI",10); AutoScaleMode=AutoScaleMode.Dpi; MinimumSize=new Size(1120,710); Size=new Size(1340,790);
   try { Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch {}
   var root=Table(4,4); root.Padding=new Padding(8); root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,180)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,252)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,186)); Rows(root,76,-1,58,40); Controls.Add(root);
   var header=Table(2,2); header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,76)); Rows(header,43,-1); header.BackColor=bg;
   var brand=Label("PSHIGORLINS",25,true); brand.ForeColor=Color.FromArgb(84,213,237); header.Controls.Add(brand,0,0); var subtitle=Label("Ferramenta de Reparo Geral do Windows | Versão 6.1",11,false); subtitle.Font=new Font("Segoe UI",11,FontStyle.Italic); header.Controls.Add(subtitle,0,1);
   var avatar=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,Image=Img("profileArt")}; header.Controls.Add(avatar,1,0); header.SetRowSpan(avatar,2); root.Controls.Add(header,0,0); root.SetColumnSpan(header,4);
   nav=Table(1,cats.Length+1); nav.BackColor=surface; nav.Padding=new Padding(6); Rows(nav,new[]{28}.Concat(Enumerable.Repeat(-1,cats.Length)).ToArray()); nav.Controls.Add(Label("FERRAMENTAS",10,true),0,0);
   for(int i=0;i<cats.Length;i++){int g=i;var b=Btn(cats[i],catIcons[i],card,delegate{Cue("Nav");ShowGroup(g);}); navButtons.Add(b);nav.Controls.Add(b,0,i+1);} root.Controls.Add(nav,0,1);
   var center=Table(1,2); Rows(center,-3,-1); root.Controls.Add(center,1,1);
   var tasks=Table(1,3); tasks.BackColor=surface; tasks.Padding=new Padding(8); Rows(tasks,34,44,-1); title=Label("",16,true); hint=Label("",9,false); hint.ForeColor=muted; hint.Font=new Font("Segoe UI",9,FontStyle.Italic); tasks.Controls.Add(title,0,0); tasks.Controls.Add(hint,0,1); taskScroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true}; taskGrid=Table(2,1); taskGrid.Dock=DockStyle.Top; taskGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); taskGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); taskScroll.Controls.Add(taskGrid); tasks.Controls.Add(taskScroll,0,2); center.Controls.Add(tasks,0,0);
   var log=Table(1,2); Rows(log,26,-1); log.Controls.Add(Label("REGISTRO DE EXECUÇÃO | SAÍDA DOS COMANDOS",9,true),0,0); output=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,BackColor=Color.FromArgb(8,15,24),ForeColor=Color.FromArgb(185,221,202),Font=new Font("Consolas",10)}; log.Controls.Add(output,0,1); center.Controls.Add(log,0,1);
   shortcuts=Table(1,10); shortcuts.Padding=new Padding(6); shortcuts.BackColor=surface; Rows(shortcuts,30,52,52,52,52,30,34,72,48,-1); shortcuts.Controls.Add(Label("ATALHOS RÁPIDOS",12,true),0,0);
   shortcuts.Controls.Add(Btn("Diagnóstico","search",C("#1D4E89"),delegate{Preset(new[]{2,3,6,23,24,25,33,34,39,42});}),0,1); shortcuts.Controls.Add(Btn("Manutenção básica","kit",C("#176A52"),delegate{Preset(new[]{3,6,10,17,20,42});}),0,2); shortcuts.Controls.Add(Btn("Limpar seleção","clean",C("#8A5019"),delegate{Preset(new int[0]);}),0,3); shortcuts.Controls.Add(Btn("Relatórios","folder",C("#60419A"),delegate{OpenLog();}),0,4);
   shortcuts.Controls.Add(Label("UNIDADE DE DISCO",10,true),0,5); drives=new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList}; shortcuts.Controls.Add(drives,0,6); driveNote=Label("",9,false); driveNote.Font=new Font("Segoe UI",9,FontStyle.Italic); shortcuts.Controls.Add(driveNote,0,7); audio=Btn(mute?"SOM: DESATIVADO":"SOM: ATIVADO","power",card,delegate{ToggleSound();}); shortcuts.Controls.Add(audio,0,8); foreach(Control control in shortcuts.Controls) { if(control is Button) control.Font=new Font("Segoe UI",11,FontStyle.Bold); } root.Controls.Add(shortcuts,2,1);
   var social=Table(1,8); social.BackColor=surface; social.Padding=new Padding(6); Rows(social,50,52,52,52,52,52,52,-1); var socialTitle=Label("MINHAS REDES SOCIAIS E CONTATO",10,true);socialTitle.ForeColor=Color.Gold;social.Controls.Add(socialTitle,0,0);
   string[] socialNames={"YouTube","Instagram","WhatsApp","Discord","Apoie via PIX","Loja de jogos"}, socialIcons={"play","camera","phone","purple","heart","game"}, socialColors={"#B91C1C","#A21CAF","#167C49","#4F46B5","#0F766E","#9A5414"}, links={"https://www.youtube.com/@PSHigorLins","https://www.instagram.com/pshigorlins/","https://chat.whatsapp.com/HZiDq4kkND497fkoItkmRv?mode=hqrt3","https://discord.gg/QZEq8gngNC","https://livepix.gg/pshigorlins","https://nevoargame.com/"};
   for(int i=0;i<links.Length;i++){string u=links[i];social.Controls.Add(Btn(socialNames[i],socialIcons[i],C(socialColors[i]),delegate{Cue("Click");OpenUrl(u);}),0,i+1);} social.Controls.Add(Label("Siga o PSHIGORLINS!",9,false),0,7);root.Controls.Add(social,3,1);
   var actions=Table(3,1);actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,22));actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,39));actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,39));Rows(actions,-1); count=Label("",11,true);count.ForeColor=Color.FromArgb(84,213,237);actions.Controls.Add(count,0,0);start=Btn("INICIAR REPAROS / TAREFAS","play",C("#0C8794"),async delegate{await RunQueue();});halt=Btn("PARAR APÓS TAREFA ATUAL","stop",C("#A53950"),delegate{stop=true;halt.Enabled=false;status.Text="Parada solicitada. A tarefa atual será concluída.";Cue("Stop");});halt.Enabled=false;actions.Controls.Add(start,1,0);actions.Controls.Add(halt,2,0);root.Controls.Add(actions,0,2);root.SetColumnSpan(actions,4);
   var footer=Table(1,2);Rows(footer,12,-1);progress=new ProgressBar{Dock=DockStyle.Fill};status=Label("Pronto. Nenhuma alteração automática realizada.",9,false);footer.Controls.Add(progress,0,0);footer.Controls.Add(status,0,1);root.Controls.Add(footer,0,3);root.SetColumnSpan(footer,4);
   RefreshDrives(); ShowGroup(0); UpdateSelection(); ResizeEnd+=delegate{if(!busy)ShowGroup(activeGroup);};
   Shown+=delegate{ShowGroup(activeGroup);Cue("Welcome"); MessageBox.Show(this,"ATENÇÃO: esta ferramenta utiliza ADMINISTRADOR e utilitários nativos do Windows (CMD e componentes do sistema).\n\nFaça BACKUP antes de reparos. Algumas tarefas exigem REINICIALIZAÇÃO. Nenhuma tarefa começa sem sua confirmação.\n\nVersão C#: não executa scripts PowerShell. Algumas opções são manuais.","PSHIGORLINS | Bem-vindo",MessageBoxButtons.OK,MessageBoxIcon.Information);};
   FormClosing+=delegate(object sender,FormClosingEventArgs e){if(busy){e.Cancel=true;MessageBox.Show(this,"Aguarde o término ou solicite a parada segura.");}};
  }
  void ValidateCatalog(){
   var expected=Enumerable.Range(1,49).ToArray();
   if(names.Length!=49 || icons.Length!=49 || cats.Length!=10 || catIcons.Length!=10 || groups.Length!=10 || !groups.SelectMany(g=>g).OrderBy(n=>n).SequenceEqual(expected) || !order.OrderBy(n=>n).SequenceEqual(expected))
    throw new InvalidOperationException("Catálogo de tarefas incompleto ou duplicado.");
   var resources=new HashSet<string>(Assembly.GetExecutingAssembly().GetManifestResourceNames(),StringComparer.Ordinal);
   foreach(string k in icons.Concat(catIcons).Concat(new[]{"profileArt","play","camera","phone","purple","heart","game","kit","clean","folder","stop","power","download","check"}).Distinct())
    if(!resources.Contains(k+".png"))throw new InvalidOperationException("Imagem ausente: "+k);
   foreach(string k in new[]{"Check","Click","Done","Error","Finish","Install","Nav","Off","Start","Stop","Warn","Welcome","Work"})
    if(!resources.Contains(k+".wav"))throw new InvalidOperationException("Som ausente: "+k);
  }
  Color C(string s){return ColorTranslator.FromHtml(s);} 
  TableLayoutPanel Table(int cols,int rows){var t=new TableLayoutPanel{ColumnCount=cols,RowCount=rows,Dock=DockStyle.Fill,Margin=new Padding(3),GrowStyle=TableLayoutPanelGrowStyle.FixedSize};if(cols==1)t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));return t;}
  void Rows(TableLayoutPanel t,params int[] sizes){foreach(int s in sizes)t.RowStyles.Add(new RowStyle(s<0?SizeType.Percent:SizeType.Absolute,Math.Abs(s)));}
  Label Label(string s,float size,bool bold){return new Label{Text=s,Dock=DockStyle.Fill,ForeColor=fg,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),TextAlign=ContentAlignment.MiddleLeft};}
  Button Btn(string text,string icon,Color color,EventHandler click){var b=new Button{Text=text,Dock=DockStyle.Fill,BackColor=color,ForeColor=fg,FlatStyle=FlatStyle.Flat,UseVisualStyleBackColor=false,Font=new Font("Segoe UI",10,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft,ImageAlign=ContentAlignment.MiddleLeft,TextImageRelation=TextImageRelation.ImageBeforeText,Image=Img(icon),Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.Click+=click;return b;}
  Image Img(string key){if(imageCache.ContainsKey(key))return imageCache[key];using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(key+".png")){if(s==null)return null;using(var im=Image.FromStream(s)){var b=new Bitmap(im);imageCache[key]=b;return b;}}}
  void Cue(string key){if(mute)return;try{if(!soundCache.ContainsKey(key)){var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(key+".wav");if(s==null)return;audioStreams.Add(s);var p=new SoundPlayer(s);p.Load();soundCache[key]=p;}if(lastSound!=null)lastSound.Stop();lastSound=soundCache[key];lastSound.Play();}catch{}}
  void ToggleSound(){mute=!mute;try{string f=Path.Combine(logDir,"Sons-desativados.flag");if(mute){if(lastSound!=null)lastSound.Stop();File.WriteAllText(f,"");}else{File.Delete(f);Cue("Click");}}catch{}audio.Text=mute?"SOM: DESATIVADO":"SOM: ATIVADO";}
  void ShowGroup(int g){
   activeGroup=g;
   for(int i=0;i<navButtons.Count;i++)navButtons[i].BackColor=i==g?accent:card;
   title.Text=cats[g].ToUpperInvariant()+" | "+groups[g].Length+" opções";
   hint.Text=g==4?"CHKDSK e otimização: escolha a UNIDADE. Limpeza geral independe do disco.":g==5?"DNS limpa o cache local. Winsock e TCP/IP podem exigir reinicialização.":g==9?"Identifique modelos e abra o suporte oficial. Nenhum driver ou BIOS é instalado automaticamente.":g==2?"Consulte ou atualize aplicativos via WinGet. Windows Update abre as configurações do Windows.":"Selecione as tarefas desejadas e confira o relatório.";
   taskGrid.SuspendLayout();
   try{
    while(taskGrid.Controls.Count>0){Control old=taskGrid.Controls[0];taskGrid.Controls.Remove(old);old.Dispose();}
    visibleChecks.Clear();taskGrid.RowStyles.Clear();
    int available=Math.Max(240,taskScroll.ClientSize.Width-24);
    int half=available/2-72, whole=available-72;
    var positions=new List<int[]>();var heights=new List<int>();int row=0,col=0;
    using(var font=new Font("Segoe UI",10,FontStyle.Bold)){
     foreach(int id in groups[g]){
      int width=TextRenderer.MeasureText(names[id-1],font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPadding).Width;
      bool wide=id==2||id==10||width>half;
      if(wide&&col!=0){row++;col=0;}
      while(heights.Count<=row)heights.Add(46);
      if(wide&&width>whole)heights[row]=64;
      positions.Add(new[]{id,col,row,wide?2:1});
      if(wide||col==1){row++;col=0;}else col=1;
     }
    }
    taskGrid.RowCount=heights.Count;
    foreach(int h in heights)taskGrid.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
    taskGrid.Height=heights.Sum()+4;
    foreach(var pos in positions){
     int n=pos[0];var p=Table(2,1);p.BackColor=selected.Contains(n)?accent:card;
     p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,30));p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Rows(p,-1);
     var icon=new PictureBox{Image=Img(icons[n-1]),Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.CenterImage,Cursor=Cursors.Hand};
     var cb=new CheckBox{Text=names[n-1],Dock=DockStyle.Fill,Margin=new Padding(0),Font=new Font("Segoe UI",10,FontStyle.Bold),ForeColor=fg,Checked=selected.Contains(n),Enabled=!busy,UseCompatibleTextRendering=true};
     cb.CheckedChanged+=delegate{if(cb.Checked)selected.Add(n);else selected.Remove(n);p.BackColor=cb.Checked?accent:card;Cue(cb.Checked?"Click":"Off");UpdateSelection();};
     icon.Click+=delegate{if(cb.Enabled)cb.Checked=!cb.Checked;};
     p.Controls.Add(icon,0,0);p.Controls.Add(cb,1,0);taskGrid.Controls.Add(p,pos[1],pos[2]);if(pos[3]==2)taskGrid.SetColumnSpan(p,2);visibleChecks.Add(cb);
    }
   }finally{taskGrid.ResumeLayout();}
  }
  void RefreshDrives(){string old=drives.SelectedItem as string;drives.Items.Clear();foreach(var d in DriveInfo.GetDrives()){try{if(d.IsReady&&(d.DriveType==DriveType.Fixed||d.DriveType==DriveType.Removable))drives.Items.Add(d.Name.Substring(0,2));}catch{}}if(old!=null&&drives.Items.Contains(old))drives.SelectedItem=old;else drives.SelectedIndex=-1;}
  void UpdateSelection(){if(count==null)return;count.Text=selected.Count+" tarefa(s) selecionada(s)";bool needs=selected.Any(n=>diskTasks.Contains(n));if(needs&&!drives.Enabled)RefreshDrives();drives.Enabled=needs&&!busy;driveNote.Text=needs?"ATENÇÃO: escolha o disco correto antes de iniciar.":"Disponível ao selecionar CHKDSK ou otimização.";driveNote.ForeColor=needs?Color.Gold:muted;start.Enabled=!busy&&selected.Count>0;}
  void Preset(IEnumerable<int> ids){if(busy)return;selected.Clear();foreach(int n in ids)selected.Add(n);Cue("Click");ShowGroup(activeGroup);UpdateSelection();}
  void OpenUrl(string url){try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}catch(Exception e){MessageBox.Show(this,e.Message);}}
  void OpenLog(){try{Process.Start(new ProcessStartInfo(logDir){UseShellExecute=true});}catch(Exception e){MessageBox.Show(this,e.Message);}}
  bool Ask(string message){return (bool)Invoke(new Func<bool>(delegate{Cue("Warn");return MessageBox.Show(this,message,"PSHIGORLINS | Confirmação",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}));}
  void Write(string message){if(logFile!=null)File.AppendAllText(logFile,message+Environment.NewLine,Encoding.UTF8);Invoke(new Action(delegate{output.AppendText(message+Environment.NewLine);}));}
  async Task RunQueue(){
   if(busy||selected.Count==0)return;
   var queue=order.Where(selected.Contains).ToArray();
   if(queue.Contains(1)&&queue.Length>1){MessageBox.Show(this,"Execute primeiro o ponto de restauração manual, confirme sua criação e depois selecione as demais tarefas.");return;}
   bool needs=queue.Any(diskTasks.Contains);
   if(needs){RefreshDrives();if(drives.SelectedItem==null){MessageBox.Show(this,"Selecione a UNIDADE antes de executar.");drives.Focus();return;}}
   drive=needs?(string)drives.SelectedItem:null;
   if(needs&&MessageBox.Show(this,"Confirmar a unidade "+drive+" para todas as tarefas de disco?","ATENÇÃO",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
   if(MessageBox.Show(this,"Executar "+queue.Length+" tarefas? Algumas alteram o sistema.","CONFIRMAR",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
   string nextLog=Path.Combine(logDir,"Repair-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")+".txt");
   try{File.WriteAllText(nextLog,"PSHIGORLINS 6.1 | "+DateTime.Now.ToString("o")+Environment.NewLine+"Fila: "+string.Join(", ",queue)+Environment.NewLine+"Unidade: "+(drive??"não aplicável")+Environment.NewLine,Encoding.UTF8);}
   catch(Exception ex){MessageBox.Show(this,"Não foi possível criar o log. Nenhuma tarefa foi iniciada.\n"+ex.Message);return;}
   logFile=nextLog;busy=true;stop=false;reboot=false;output.Clear();progress.Maximum=queue.Length;progress.Value=0;halt.Enabled=true;nav.Enabled=false;taskGrid.Enabled=false;shortcuts.Enabled=false;UpdateSelection();Cue("Start");
   int ok=0,fail=0,manual=0,done=0;string queueError=null;
   try{
    foreach(int n in queue){
     if(stop)break;
     status.Text="Executando: "+names[n-1];Cue(new[]{12,13,15,16,27}.Contains(n)?"Install":changes.Contains(n)?"Work":"Check");
     string taskError=null;
     try{
      string result=await Task.Run(()=>{Write("\n=== "+n+" | "+names[n-1]+" ===");string r=Execute(n);Write(r);return r;});
      bool pending=result.StartsWith("Manual")||result.StartsWith("Cancelado")||result.StartsWith("Verificar");
      if(pending)manual++;else ok++;
      Cue(pending?"Warn":"Done");
     }catch(Exception ex){fail++;taskError=ex.ToString();}
     if(taskError!=null){
      try{await Task.Run(()=>Write("FALHA: "+taskError));}
      catch(Exception ex){queueError="Não foi possível registrar a falha: "+ex.Message;}
      Cue("Error");
     }
     done++;progress.Value=done;
     if(queueError!=null)break;
    }
    halt.Enabled=false;
    status.Text=string.Format("Processadas: {0}/{1} | Falhas: {2} | Pendentes/manuais: {3}",done,queue.Length,fail,manual);
    string summary=status.Text+"\nConcluídas sem erro registrado: "+ok+".\nNão executadas: "+(queue.Length-done)+".\n"+(stop?"Parada solicitada.\n":"")+(reboot?"REINICIALIZAÇÃO pode ser necessária.\n":"")+(queueError==null?"":queueError+"\n")+"Confira o log. Siga o PSHIGORLINS nas redes sociais!";
    try{await Task.Run(()=>Write(summary));}catch(Exception ex){queueError=ex.Message;summary+="\nATENÇÃO: falha ao salvar o relatório final: "+queueError;}
    Cue(fail>0||queueError!=null?"Error":stop?"Stop":manual>0?"Warn":"Finish");
    MessageBox.Show(this,summary,"PSHIGORLINS | Execução encerrada",MessageBoxButtons.OK,fail>0||queueError!=null?MessageBoxIcon.Warning:MessageBoxIcon.Information);
   }catch(Exception ex){status.Text="Fila interrompida por erro. Confira o log.";MessageBox.Show(this,ex.ToString(),"Erro na execução",MessageBoxButtons.OK,MessageBoxIcon.Error);}
   finally{busy=false;nav.Enabled=true;taskGrid.Enabled=true;shortcuts.Enabled=true;halt.Enabled=false;UpdateSelection();}
  }
  string Native(string exe,string args,params int[] accepted){string path=Path.Combine(Environment.SystemDirectory,exe);return RunProcess(path,args,false,accepted);}
  string RunProcess(string path,string args,bool interactive,params int[] accepted){if(!File.Exists(path))throw new FileNotFoundException("Utilitário indisponível",path);Write(path+" "+args);using(var p=new Process()){p.StartInfo=new ProcessStartInfo(path,args){UseShellExecute=interactive,CreateNoWindow=!interactive,RedirectStandardOutput=!interactive,RedirectStandardError=!interactive,WorkingDirectory=Environment.SystemDirectory};if(!interactive){var enc=Encoding.GetEncoding(System.Globalization.CultureInfo.CurrentCulture.TextInfo.OEMCodePage);p.StartInfo.StandardOutputEncoding=enc;p.StartInfo.StandardErrorEncoding=enc;}p.Start();if(!interactive){var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();p.WaitForExit();Task.WaitAll(stdout,stderr);Write(stdout.Result);if(stderr.Result.Length>0)Write(stderr.Result);}else p.WaitForExit();int code=p.ExitCode;Write("Código de saída: "+code);if(code==3010||code==1641){reboot=true;return "Concluído; reinicialização necessária.";}if(code!=0&&!accepted.Contains(code))throw new Exception("Código de saída: "+code);if(code!=0)return "Verificar: código "+code+"; consulte a saída do utilitário.";return "Processo encerrado; consulte saída e relatório.";}}
  string Dism(string arg){return Native("dism.exe","/Online /Cleanup-Image "+arg);}
  void Wmi(string ns,string query,params string[] fields){using(var searcher=new ManagementObjectSearcher(ns,query))using(var results=searcher.Get()){foreach(ManagementObject o in results){using(o){Write(string.Join(" | ",fields.Select(f=>f+": "+FormatValue(o[f]))));}}}}
  static string FormatValue(object v){var a=v as Array;if(a==null)return Convert.ToString(v);return string.Join(", ",a.Cast<object>().Select(x=>Convert.ToString(x)));}
  void Drives(){foreach(var d in DriveInfo.GetDrives()){try{if(d.IsReady)Write(d.Name+" | "+d.DriveFormat+" | livres: "+d.AvailableFreeSpace/1073741824+" GB / "+d.TotalSize/1073741824+" GB");}catch(Exception e){Write(d.Name+": "+e.Message);}}}
  string Disk(){if(drive==null||drive.Length!=2||drive[1]!=':'||!char.IsLetter(drive[0]))throw new Exception("Unidade inválida");var d=new DriveInfo(drive);if(!d.IsReady||!(d.DriveType==DriveType.Fixed||d.DriveType==DriveType.Removable))throw new Exception("Unidade indisponível");return drive;}
  string Defender(string args){string p=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Windows Defender","MpCmdRun.exe");return RunProcess(p,args,false);}
  string Manual(string message,string url){if(!Ask(message+"\n\nAbrir a página ou ferramenta oficial?"))return "Cancelado";Invoke(new Action(()=>Process.Start(new ProcessStartInfo(url){UseShellExecute=true})));return "Manual: ação aberta; instalação ou reparo não confirmado.";}

  // Resolve the registered Microsoft App Installer package, never an executable from PATH or a user-writable alias.
  [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
  static extern int GetPackagesByPackageFamily(string family,ref uint count,IntPtr fullNames,ref uint bufferLength,IntPtr buffer);
  [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
  static extern int GetPackagePathByFullName(string fullName,ref uint length,StringBuilder path);
  string FindWinGet(){
   uint count=0,length=0;
   int code=GetPackagesByPackageFamily("Microsoft.DesktopAppInstaller_8wekyb3d8bbwe",ref count,IntPtr.Zero,ref length,IntPtr.Zero);
   if(count==0){if(code==0||code==122)return null;throw new InvalidOperationException("Consulta do App Installer: "+code);}
   if(code!=122||count>128||length>262144)throw new InvalidOperationException("Não foi possível consultar o App Installer: "+code);
   IntPtr pointers=IntPtr.Zero,buffer=IntPtr.Zero;
   var candidates=new List<KeyValuePair<Version,string>>();
   try{
    pointers=Marshal.AllocHGlobal(checked((int)count*IntPtr.Size));buffer=Marshal.AllocHGlobal(checked((int)length*2));
    code=GetPackagesByPackageFamily("Microsoft.DesktopAppInstaller_8wekyb3d8bbwe",ref count,pointers,ref length,buffer);
    if(code!=0)throw new InvalidOperationException("Consulta do App Installer: "+code);
    string trusted=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"WindowsApps")+Path.DirectorySeparatorChar;
    for(int i=0;i<(int)count;i++){
     string full=Marshal.PtrToStringUni(Marshal.ReadIntPtr(pointers,i*IntPtr.Size));
     if(String.IsNullOrEmpty(full)||!full.StartsWith("Microsoft.DesktopAppInstaller_",StringComparison.OrdinalIgnoreCase)||!full.EndsWith("_8wekyb3d8bbwe",StringComparison.OrdinalIgnoreCase))continue;
     var parts=full.Split('_');Version ver;
     if(parts.Length!=5||!Version.TryParse(parts[1],out ver))continue;
     if(!String.Equals(parts[2],"x64",StringComparison.OrdinalIgnoreCase))continue;
     uint size=0;int rc=GetPackagePathByFullName(full,ref size,null);
     if(rc!=122||size==0||size>32768)continue;
     var path=new StringBuilder((int)size);
     if(GetPackagePathByFullName(full,ref size,path)!=0)continue;
     string dir=Path.GetFullPath(path.ToString()).TrimEnd(Path.DirectorySeparatorChar);
     if(!dir.StartsWith(trusted,StringComparison.OrdinalIgnoreCase)||!String.Equals(Path.GetFileName(dir),full,StringComparison.OrdinalIgnoreCase))continue;
     string exe=Path.Combine(dir,"winget.exe");
     if(File.Exists(exe))candidates.Add(new KeyValuePair<Version,string>(ver,exe));
    }
   }finally{if(pointers!=IntPtr.Zero)Marshal.FreeHGlobal(pointers);if(buffer!=IntPtr.Zero)Marshal.FreeHGlobal(buffer);}
   return candidates.OrderByDescending(x=>x.Key).Select(x=>x.Value).FirstOrDefault();
  }
  string UpdateApps(bool install){
   if(!Ask(install?"ATUALIZAR APLICATIVOS: o WinGet tentará atualizar os aplicativos elegíveis da fonte oficial winget. Feche os programas e salve seu trabalho. Aceita os termos da fonte e dos pacotes? Alguns instaladores podem pedir atenção. A parada só ocorrerá após esta tarefa.":"CONSULTAR ATUALIZAÇÕES: consultar a fonte oficial winget e aceitar os termos da fonte? Nenhum aplicativo será instalado."))return "Cancelado";
   string exe=FindWinGet();
   if(exe==null)return Manual("WinGet não encontrado no App Installer registrado na pasta protegida do Windows. Instale ou atualize o Instalador de Aplicativo pela Microsoft Store e tente novamente. Não será executado um arquivo desconhecido.","https://learn.microsoft.com/pt-br/windows/package-manager/winget/");
   if(stop)return "Cancelado: parada solicitada.";
   Write("WinGet registrado: "+exe);
   string args=install?"upgrade --all --source winget --accept-source-agreements --accept-package-agreements --disable-interactivity":"upgrade --source winget --accept-source-agreements --disable-interactivity";
   // Do not force pinned/unknown packages, ignore hashes, or request a reboot.
   try{RunProcess(exe,"--version",false);if(stop)return "Cancelado: parada solicitada.";string result=RunProcess(exe,args,false,unchecked((int)0x8A15002B));if(result.StartsWith("Verificar: código "))return "Nenhuma atualização aplicável encontrada pelo WinGet.";}
   catch(Exception ex){throw new InvalidOperationException("WinGet não concluiu a operação. Confira o log e o App Installer. "+ex.Message,ex);}
   return install?"Verificar: WinGet terminou. Consulte os resultados por aplicativo; alguns podem ter sido ignorados ou exigir ação manual.":"Consulta concluída; confira a lista de atualizações no registro.";
  }
  List<string[]> HardwareRows(string query,params string[] fields){
   var rows=new List<string[]>();
   using(var q=new ManagementObjectSearcher(@"root\cimv2",query)){
    q.Options.Timeout=TimeSpan.FromSeconds(25);
    using(var results=q.Get())foreach(ManagementObject o in results)using(o){rows.Add(fields.Select(f=>FormatValue(o[f])).ToArray());}
   }
   return rows;
  }
  void LogHardware(string title,List<string[]> rows){Write(title+":");if(rows.Count==0)Write("Não identificado pelo Windows.");foreach(var row in rows)Write(String.Join(" | ",row));}
  string HardwareInventory(){
   LogHardware("Computador (fabricante e modelo)",HardwareRows("SELECT Manufacturer,Model FROM Win32_ComputerSystem","Manufacturer","Model"));
   LogHardware("Placa-mãe (fabricante, modelo, revisão)",HardwareRows("SELECT Manufacturer,Product,Version FROM Win32_BaseBoard","Manufacturer","Product","Version"));
   LogHardware("Processador",HardwareRows("SELECT Manufacturer,Name FROM Win32_Processor","Manufacturer","Name"));
   LogHardware("Placas de vídeo (modelo, versão do driver)",HardwareRows("SELECT Name,AdapterCompatibility,DriverVersion FROM Win32_VideoController","Name","AdapterCompatibility","DriverVersion"));
   LogHardware("BIOS (somente consulta)",HardwareRows("SELECT Manufacturer,SMBIOSBIOSVersion FROM Win32_BIOS","Manufacturer","SMBIOSBIOSVersion"));
   return "Modelos registrados; use as opções de suporte para localizar drivers.";
  }
  static string VendorKey(string text){return (text??"").ToUpperInvariant();}
  void AddOemLink(List<KeyValuePair<string,string>> links,string brand){
   string b=VendorKey(brand);string label=null,url=null;
   if(b.Contains("ASUSTEK")||b.Contains("ASUS")){label="ASUS";url="https://www.asus.com/br/support/";}
   else if(b.Contains("GIGABYTE")||b.Contains("AORUS")){label="Gigabyte";url="https://www.gigabyte.com/Support";}
   else if(b.Contains("MICRO-STAR")||b.Contains("MICRO STAR")||b=="MSI"){label="MSI";url="https://www.msi.com/support/download";}
   else if(b.Contains("ASROCK")){label="ASRock";url="https://www.asrock.com/support/";}
   else if(b.Contains("DELL")||b.Contains("ALIENWARE")){label="Dell";url="https://www.dell.com/support/home/pt-br";}
   else if(b=="HP"||b.Contains("HEWLETT")||b.Contains("HP INC")){label="HP";url="https://support.hp.com/br-pt/drivers";}
   else if(b.Contains("LENOVO")){label="Lenovo";url="https://pcsupport.lenovo.com/br/pt/";}
   else if(b.Contains("ACER")){label="Acer";url="https://www.acer.com/br-pt/support/drivers-and-manuals";}
   else if(b.Contains("SAMSUNG")){label="Samsung";url="https://www.samsung.com/br/support/";}
   else if(b.Contains("VAIO")||b.Contains("POSITIVO")){label=b.Contains("VAIO")?"VAIO":"Positivo";url=b.Contains("VAIO")?"https://www.br.vaio.com/drivers/":"https://prd.meupositivo.com.br/para-voce/suporte-tecnico/drivers";}
   else if(b.Contains("MICROSOFT")){label="Microsoft Surface";url="https://support.microsoft.com/surface";}
   if(url!=null)AddLink(links,label+" - suporte do fabricante",url);
  }
  static void AddLink(List<KeyValuePair<string,string>> links,string label,string url){if(!links.Any(x=>x.Value==url))links.Add(new KeyValuePair<string,string>(label,url));}
  string DriverGuide(int kind){
   var links=new List<KeyValuePair<string,string>>();var lines=new List<string>();
   var systems=HardwareRows("SELECT Manufacturer,Model FROM Win32_ComputerSystem","Manufacturer","Model");
   var boards=HardwareRows("SELECT Manufacturer,Product,Version FROM Win32_BaseBoard","Manufacturer","Product","Version");
   foreach(var row in systems){lines.Add("Computador: "+String.Join(" | ",row));AddOemLink(links,row[0]);if(VendorKey(row[1]).Contains("VAIO"))AddOemLink(links,"VAIO");}
   foreach(var row in boards){lines.Add("Placa-mãe: "+String.Join(" | ",row));AddOemLink(links,row[0]);}
   if(kind==45){
    foreach(var row in HardwareRows("SELECT Name,AdapterCompatibility,DriverVersion,PNPDeviceID FROM Win32_VideoController","Name","AdapterCompatibility","DriverVersion","PNPDeviceID")){
     lines.Add("Vídeo: "+String.Join(" | ",row));string b=VendorKey(String.Join(" ",row));
     if(b.Contains("VEN_10DE")||b.Contains("NVIDIA"))AddLink(links,"NVIDIA - drivers de vídeo","https://www.nvidia.com/pt-br/drivers/");
     if(b.Contains("VEN_1002")||b.Contains("RADEON")||b.Contains("AMD")||b.Contains("ATI TECHNOLOGIES"))AddLink(links,"AMD - drivers de vídeo","https://www.amd.com/pt/support");
     if(b.Contains("VEN_8086")||b.Contains("INTEL"))AddLink(links,"Intel - assistente oficial","https://www.intel.com.br/content/www/br/pt/support/detect.html");
    }
   }
   if(kind==46){
    foreach(var row in HardwareRows("SELECT Manufacturer,Name FROM Win32_Processor","Manufacturer","Name")){
     lines.Add("Processador: "+String.Join(" | ",row));string b=VendorKey(String.Join(" ",row));
     if(b.Contains("AMD"))AddLink(links,"AMD - chipset e vídeo integrado","https://www.amd.com/pt/support");
     if(b.Contains("INTEL"))AddLink(links,"Intel - suporte e drivers","https://www.intel.com.br/content/www/br/pt/support/detect.html");
    }
   }
   if(kind==47)lines.Add("Confira a revisão da placa e o modelo exato. A ferramenta não atualiza BIOS.");
   if(kind==46)lines.Add("O processador em si normalmente não precisa de um driver separado. Procure chipset e vídeo integrado; em notebooks prefira o suporte do fabricante do computador.");
   if(kind==45)lines.Add("Em notebooks, confira primeiro o fabricante do computador. Para mais de uma GPU, confira todos os modelos.");
   if(links.Count==0)lines.Add("Fabricante não reconhecido: consulte o modelo registrado no site oficial do fabricante; não será escolhido um driver por aproximação.");
   AddLink(links,"Windows Update - drivers opcionais","ms-settings:windowsupdate");
   foreach(string line in lines)Write(line);
   foreach(var link in links)Write(link.Key+": "+link.Value);
   Invoke(new Action(delegate{ShowDriverDialog(names[kind-1],lines,links);}));
   return "Manual: modelos e links oficiais exibidos; nenhum driver foi instalado.";
  }
  void ShowDriverDialog(string caption,List<string> lines,List<KeyValuePair<string,string>> links){
   using(var dialog=new Form{Text=caption,StartPosition=FormStartPosition.CenterParent,Size=new Size(690,460),MinimumSize=new Size(530,360),BackColor=bg,ForeColor=fg,Font=Font,ShowInTaskbar=false,MinimizeBox=false,MaximizeBox=false}){
    var layout=Table(1,5);layout.Padding=new Padding(10);Rows(layout,32,-2,30,-1,48);dialog.Controls.Add(layout);
    layout.Controls.Add(Label("MODELOS IDENTIFICADOS PELO WINDOWS",12,true),0,0);
    var info=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,WordWrap=true,BackColor=surface,ForeColor=fg,Text=String.Join(Environment.NewLine+Environment.NewLine,lines)};layout.Controls.Add(info,0,1);
    layout.Controls.Add(Label("Selecione um site oficial para abrir:",10,true),0,2);
    var choices=new ListBox{Dock=DockStyle.Fill,BackColor=card,ForeColor=fg};foreach(var item in links)choices.Items.Add(item.Key);choices.SelectedIndex=0;layout.Controls.Add(choices,0,3);
    var buttons=Table(2,1);buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65));buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,35));Rows(buttons,-1);layout.Controls.Add(buttons,0,4);
    buttons.Controls.Add(Btn("Abrir site oficial","download",accent,delegate{if(choices.SelectedIndex>=0)OpenUrl(links[choices.SelectedIndex].Value);}),0,0);
    buttons.Controls.Add(Btn("Fechar","check",card,delegate{dialog.Close();}),1,0);dialog.ShowDialog(this);
   }
  }

  string Execute(int n){switch(n){
   case 1:if(!Ask("Abra a Proteção do Sistema e crie um ponto de restauração antes de prosseguir. Continuar?"))return "Cancelado";Invoke(new Action(()=>Process.Start(Path.Combine(Environment.SystemDirectory,"SystemPropertiesProtection.exe"))));return "Manual: Proteção do Sistema aberta; crie e confirme o ponto antes de executar reparos.";
   case 2:Wmi(@"root\cimv2","SELECT Caption,Version,BuildNumber FROM Win32_OperatingSystem","Caption","Version","BuildNumber");Wmi(@"root\cimv2","SELECT Name FROM Win32_Processor","Name");Wmi(@"root\cimv2","SELECT Name FROM Win32_VideoController","Name");Wmi(@"root\cimv2","SELECT Name,ConfigManagerErrorCode FROM Win32_PnPEntity WHERE ConfigManagerErrorCode <> 0","Name","ConfigManagerErrorCode");Drives();return "Diagnóstico registrado.";
   case 3:return Dism("/CheckHealth");case 4:return Dism("/ScanHealth");case 5: Dism("/RestoreHealth");return Dism("/ScanHealth");case 6:return Native("sfc.exe","/verifyonly");case 7:Native("sfc.exe","/scannow");return Native("sfc.exe","/verifyonly");
   case 8:if(new DriveInfo(Disk()).DriveFormat!="NTFS")throw new Exception("/scan requer NTFS.");return Native("chkdsk.exe",Disk()+" /scan",1,2);case 9:return Dism("/StartComponentCleanup");case 10:return CleanTemp();
   case 11:if(!Ask("EXCLUSÃO DEFINITIVA: esvaziar a lixeira?"))return "Cancelado";int hr=(int)Invoke(new Func<int>(()=>SHEmptyRecycleBin(Handle,null,1)));if(hr!=0)throw new Exception("Lixeira: HRESULT "+hr);return "Lixeira esvaziada.";
   case 12:return Manual("Use o Windows Update para escolher e instalar atualizações.","ms-settings:windowsupdate");
   case 13:return UpdateApps(true);
   case 14:if(!Ask("Redefinir cache da Microsoft Store?"))return "Cancelado";Invoke(new Action(()=>Process.Start(Path.Combine(Environment.SystemDirectory,"wsreset.exe"))));return "Verificar: Microsoft Store aberta; resultado não confirmado.";
   case 15:return Manual("Visual C++ 2005–2013 e v14: baixe apenas da Microsoft. Versões antigas estão fora de suporte. Instalação manual nesta candidata.","https://learn.microsoft.com/pt-br/cpp/windows/latest-supported-vc-redist");
   case 16:return Manual("DirectX June 2010: pacote legado da Microsoft, instalação manual nesta candidata.","https://www.microsoft.com/en-us/download/details.aspx?id=8109");
   case 17:return Native("ipconfig.exe","/flushdns");case 18:if(!Ask("RESET WINSOCK: pode afetar VPN e exigir reinicialização. Continuar?"))return "Cancelado";Native("netsh.exe","winsock reset");reboot=true;return "Reset executado; reinicialização necessária.";
   case 19:if(!Ask("RESET TCP/IP: pode alterar IP estático e DNS. Continuar?"))return "Cancelado";Native("netsh.exe","int ip reset");reboot=true;return "Reset executado; reinicialização necessária.";
   case 20:return Defender("-SignatureUpdate");case 21:return Defender("-Scan -ScanType 1");
   case 22:if(!Ask("CHKDSK /F pode exigir reinicialização e indisponibilidade. Possui BACKUP?"))return "Cancelado";RunProcess(Path.Combine(Environment.SystemDirectory,"chkdsk.exe"),Disk()+" /f",true,1,2);return "Verificar: consulte o resultado e eventual agendamento. A saída interativa fica na janela do CHKDSK; confirme se é necessário reiniciar.";
   case 23:var query=new System.Diagnostics.Eventing.Reader.EventLogQuery("System",System.Diagnostics.Eventing.Reader.PathType.LogName,"*[System[(Level=1 or Level=2) and TimeCreated[timediff(@SystemTime) <= 604800000]]]"){ReverseDirection=true};using(var reader=new System.Diagnostics.Eventing.Reader.EventLogReader(query)){for(int i=0;i<50;i++){using(var entry=reader.ReadEvent()){if(entry==null)break;string msg;try{msg=entry.FormatDescription();}catch{msg="Descrição indisponível";}Write(entry.TimeCreated+" | "+entry.ProviderName+" | "+entry.Id+" | "+msg);}}}return "Até 50 eventos críticos/de erro registrados.";
   case 24:Wmi(@"root\Microsoft\Windows\Storage","SELECT FriendlyName,MediaType,HealthStatus,OperationalStatus,Size FROM MSFT_PhysicalDisk","FriendlyName","MediaType","HealthStatus","OperationalStatus","Size");return "Indicadores do Windows; não substituem teste SMART completo.";
   case 25:Native("ipconfig.exe","/all");foreach(var a in Dns.GetHostAddresses("microsoft.com"))Write("DNS: "+a);using(var client=new TcpClient()){var ar=client.BeginConnect("microsoft.com",443,null,null);using(var wait=ar.AsyncWaitHandle){if(!wait.WaitOne(5000))throw new Exception("Tempo limite TCP 443");client.EndConnect(ar);}}return "DNS e conexão TCP 443 responderam.";
   case 26:string dest=Path.Combine(logDir,"Drivers-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dest);Native("dism.exe","/Online /Export-Driver /Destination:\""+dest+"\"");return "Drivers exportados para "+dest;
   case 27:if(!Ask("Ativar .NET Framework 3.5 pelo Windows?"))return "Cancelado";return Native("dism.exe","/Online /Enable-Feature /FeatureName:NetFx3 /All /NoRestart");
   case 28:if(!Ask("VERIFICAÇÃO COMPLETA do Defender pode demorar. Continuar?"))return "Cancelado";return Defender("-Scan -ScanType 2");
   case 29:return ResetUpdate();case 30:Wmi(@"root\cimv2","SELECT Name,Command,Location FROM Win32_StartupCommand","Name","Command","Location");return "Inventário registrado.";
   case 31:var processes=Process.GetProcesses();try{foreach(var p in processes.OrderByDescending(SafeMemory).Take(20)){try{Write(p.ProcessName+" | PID "+p.Id+" | MB "+SafeMemory(p)/1048576);}catch(InvalidOperationException){Write("Processo encerrado durante a consulta.");}}}finally{foreach(var p in processes)p.Dispose();}return "Inventário de memória registrado.";
   case 32:return Native("powercfg.exe","/list");case 33:foreach(string s in new[]{"wuauserv","bits","cryptsvc","msiserver","Audiosrv","AudioEndpointBuilder","Spooler","bthserv"}){using(var sc=new ServiceController(s)){try{Write(s+" | "+sc.Status);}catch(Exception e){Write(s+" | "+e.Message);}}}return "Serviço parado não implica defeito.";
   case 34:foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64})using(var baseKey=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,view))using(var un=baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")){if(un!=null)foreach(string k in un.GetSubKeyNames())using(var item=un.OpenSubKey(k)){if(item!=null){string nm=Convert.ToString(item.GetValue("DisplayName"));if(nm.IndexOf("Visual C++",StringComparison.OrdinalIgnoreCase)>=0)Write(nm+" | "+item.GetValue("DisplayVersion"));}}}return "Inventário registrado.";
   case 35:return Native("defrag.exe",Disk()+" /A /V");case 36:if(!Ask("Otimizar a unidade "+Disk()+" conforme o tipo de mídia?"))return "Cancelado";return Native("defrag.exe",Disk()+" /O /U /V");
   case 37:if(!Ask("Diagnóstico de memória pode solicitar reinicialização. Continuar?"))return "Cancelado";Invoke(new Action(()=>Process.Start(Path.Combine(Environment.SystemDirectory,"mdsched.exe"))));return "Verificar: ferramenta aberta; teste não confirmado.";
   case 38:return Native("powercfg.exe","/batteryreport /output \""+Path.Combine(logDir,"Battery-"+Guid.NewGuid().ToString("N")+".html")+"\"");
   case 39:Wmi(@"root\Microsoft\Windows\Defender","SELECT AMServiceEnabled,AntivirusEnabled,RealTimeProtectionEnabled,AntivirusSignatureVersion FROM MSFT_MpComputerStatus","AMServiceEnabled","AntivirusEnabled","RealTimeProtectionEnabled","AntivirusSignatureVersion");return "Estado do Defender registrado.";
   case 40:Wmi(@"root\default","SELECT Description,SequenceNumber,CreationTime FROM SystemRestore","Description","SequenceNumber","CreationTime");return "Pontos de restauração registrados.";
   case 41:Native("ipconfig.exe","/all");return Native("netsh.exe","interface ip show config");case 42:Drives();return "Espaço em disco registrado.";
   case 43:return HardwareInventory();
   case 44:return Manual("Abra Windows Update. No Windows 11: Opções avançadas > Atualizações opcionais > Atualizações de driver. No Windows 10: Exibir atualizações opcionais (se disponível). Escolha apenas drivers necessários.","ms-settings:windowsupdate");
   case 45:return DriverGuide(45);
   case 46:return DriverGuide(46);
   case 47:return DriverGuide(47);
   case 48:Wmi(@"root\cimv2","SELECT DeviceName,DriverProviderName,DriverVersion,DriverDate,InfName,IsSigned FROM Win32_PnPSignedDriver","DeviceName","DriverProviderName","DriverVersion","DriverDate","InfName","IsSigned");return "Inventário registrado. Não compara versões com a internet.";
   case 49:return UpdateApps(false);
   default:throw new ArgumentOutOfRangeException("n");}}
  static long SafeMemory(Process p){try{return p.WorkingSet64;}catch{return 0;}}
  string CleanTemp(){int removed=0,skipped=0;foreach(string path in new[]{Path.GetTempPath(),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Temp")}.Distinct(StringComparer.OrdinalIgnoreCase)){if(!Directory.Exists(path))continue;if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)continue;foreach(string f in Directory.GetFiles(path)){try{var info=new FileInfo(f);if(info.LastWriteTime<DateTime.Now.AddDays(-7)&&(info.Attributes&FileAttributes.ReparsePoint)==0){info.Delete();removed++;}}catch{skipped++;}}}return (skipped>0?"Verificar: ":"")+"Limpeza conservadora: "+removed+" removidos, "+skipped+" falhas/bloqueados.";}
  string ResetUpdate(){
   if(!Ask("Redefinir cache do Windows Update? Histórico local pode mudar; a pasta antiga será preservada."))return "Cancelado";
   var restart=new List<string>();var restorationErrors=new List<string>();
   try{
    foreach(string name in new[]{"bits","wuauserv"})using(var sc=new ServiceController(name)){
     sc.Refresh();
     if(sc.Status==ServiceControllerStatus.Running){
      if(!sc.CanStop)throw new InvalidOperationException("Serviço não pode ser parado: "+name);
      foreach(var dependent in sc.DependentServices)using(dependent){if(dependent.Status!=ServiceControllerStatus.Stopped)throw new InvalidOperationException("Dependência ativa: "+dependent.ServiceName+". Operação cancelada.");}
      restart.Add(name);sc.Stop();sc.WaitForStatus(ServiceControllerStatus.Stopped,TimeSpan.FromSeconds(30));
     }else if(sc.Status!=ServiceControllerStatus.Stopped)throw new InvalidOperationException("Serviço em estado transitório: "+name);
    }
    string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"SoftwareDistribution");
    if(Directory.Exists(dir)){
     if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Pasta de cache redirecionada; operação cancelada.");
     string backup=dir+".PSH-"+Guid.NewGuid().ToString("N");Directory.Move(dir,backup);Write("Cache anterior preservado em: "+backup);
    }
   }finally{
    foreach(string name in restart.AsEnumerable().Reverse()){
     try{using(var sc=new ServiceController(name)){
      sc.Refresh();if(sc.Status==ServiceControllerStatus.StopPending)sc.WaitForStatus(ServiceControllerStatus.Stopped,TimeSpan.FromSeconds(30));
      sc.Refresh();if(sc.Status==ServiceControllerStatus.Stopped)sc.Start();
      sc.WaitForStatus(ServiceControllerStatus.Running,TimeSpan.FromSeconds(30));
     }}catch(Exception ex){restorationErrors.Add(name+": "+ex.Message);}
    }
    if(restorationErrors.Count>0){string errors=string.Join("; ",restorationErrors);try{Write("FALHA ao restaurar serviços: "+errors);}catch{}throw new InvalidOperationException("Confira os serviços do Windows Update: "+errors);}
   }
   return "Verificar: cache processado; confira serviços e Windows Update.";
  }
  [DllImport("shell32.dll",CharSet=CharSet.Unicode)]static extern int SHEmptyRecycleBin(IntPtr hwnd,string root,uint flags);
  protected override void Dispose(bool disposing){if(disposing){foreach(var p in soundCache.Values){p.Stop();p.Dispose();}foreach(var s in audioStreams)s.Dispose();base.Dispose(disposing);foreach(var i in imageCache.Values)i.Dispose();}else base.Dispose(disposing);}
 }
}
