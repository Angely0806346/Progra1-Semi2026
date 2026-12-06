using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RegistroAcademico {
 static class Program {
  [STAThread] static void Main() {
   Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
   try { Base.Iniciar(); Application.Run(new Principal()); }
   catch(Exception ex) { MessageBox.Show("No se pudo iniciar SQL Server LocalDB: "+ex.Message); }
  }
 }
 static class Base {
  const string Servidor=@"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;";
  public static SqlConnection Abrir() { var c=new SqlConnection(Servidor+"Initial Catalog=AcademicaAngely;"); c.Open(); return c; }
  public static void Iniciar() {
   using(var c=new SqlConnection(Servidor+"Initial Catalog=master;")) {c.Open(); using(var q=new SqlCommand("IF DB_ID(N'AcademicaAngely') IS NULL CREATE DATABASE AcademicaAngely",c)) q.ExecuteNonQuery();}
   using(var c=Abrir()) {
    string sql=@"IF OBJECT_ID('Alumnos','U') IS NULL CREATE TABLE Alumnos(Id INT IDENTITY PRIMARY KEY,Codigo NVARCHAR(25) NOT NULL UNIQUE,Nombre NVARCHAR(100) NOT NULL);
IF OBJECT_ID('Materias','U') IS NULL CREATE TABLE Materias(Id INT IDENTITY PRIMARY KEY,Codigo NVARCHAR(25) NOT NULL UNIQUE,Nombre NVARCHAR(100) NOT NULL,UV INT NOT NULL CHECK(UV>0));
IF OBJECT_ID('Periodos','U') IS NULL CREATE TABLE Periodos(Id INT IDENTITY PRIMARY KEY,Codigo NVARCHAR(25) NOT NULL UNIQUE,Nombre NVARCHAR(100) NOT NULL);
IF OBJECT_ID('Docentes','U') IS NULL CREATE TABLE Docentes(Id INT IDENTITY PRIMARY KEY,Codigo NVARCHAR(25) NOT NULL UNIQUE,Nombre NVARCHAR(100) NOT NULL);";
    using(var q=new SqlCommand(sql,c)) q.ExecuteNonQuery();
   }
  }
 }
 public class Principal:Form {
  public Principal() {
   Text="Sistema académico"; ClientSize=new Size(760,510); StartPosition=FormStartPosition.CenterScreen;
   BackColor=Color.FromArgb(237,243,250);
   var tabs=new TabControl{Dock=DockStyle.Fill};
   foreach(string entidad in new[]{"Alumnos","Materias","Periodos","Docentes"}) { var pagina=new TabPage(entidad); pagina.Controls.Add(new Registro(entidad){Dock=DockStyle.Fill});tabs.TabPages.Add(pagina); }
   Controls.Add(tabs);
  }
 }
 public class Registro:UserControl {
  readonly string entidad; readonly TextBox codigo=new TextBox(),nombre=new TextBox(),buscar=new TextBox();
  readonly NumericUpDown uv=new NumericUpDown{Minimum=1,Maximum=30};
  readonly DataGridView tabla=new DataGridView{ReadOnly=true,AllowUserToAddRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
  readonly Label estado=new Label(); int id=0;
  bool EsMateria {get{return entidad=="Materias";}}
  public Registro(string tablaNombre) {
   entidad=tablaNombre; if(Array.IndexOf(new[]{"Alumnos","Materias","Periodos","Docentes"},entidad)<0)throw new ArgumentException();
   BackColor=Color.White; Font=new Font("Segoe UI",10);
   Controls.Add(new Label{Text=entidad,Left=20,Top=12,Width=400,Height=28,Font=new Font("Segoe UI",16,FontStyle.Bold)});
   Poner(codigo,"Código",20,55,130); Poner(nombre,"Nombre",165,55,300);
   if(EsMateria)Poner(uv,"UV",485,55,80);
   Boton("Nuevo",20,112,()=>{id=0;codigo.Clear();nombre.Clear();uv.Value=1;codigo.Focus();});
   Boton("Guardar",115,112,Guardar); Boton("Eliminar",210,112,Eliminar);
   Poner(buscar,"Buscar",20,155,340); buscar.TextChanged+=(s,e)=>Cargar();
   tabla.SetBounds(20,220,695,185);tabla.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;Controls.Add(tabla);
   tabla.CellClick+=(s,e)=>Seleccionar();
   Boton("|<",20,415,()=>Mover(0));Boton("<",115,415,()=>Mover(Math.Max(0,Indice()-1)));Boton(">",210,415,()=>Mover(Math.Min(tabla.Rows.Count-1,Indice()+1)));Boton(">|",305,415,()=>Mover(tabla.Rows.Count-1));
   estado.SetBounds(420,420,260,26);Controls.Add(estado);Cargar();
  }
  void Poner(Control c,string titulo,int x,int y,int w){Controls.Add(new Label{Text=titulo,Left=x,Top=y,Width=w});c.SetBounds(x,y+24,w,27);Controls.Add(c);}
  void Boton(string texto,int x,int y,Action accion){var b=new Button{Text=texto,Left=x,Top=y,Width=88,Height=30};b.Click+=(s,e)=>{try{accion();}catch(Exception ex){MessageBox.Show(ex.Message);}};Controls.Add(b);}
  int Indice(){return tabla.CurrentRow==null?0:tabla.CurrentRow.Index;}
  void Mover(int i){if(i>=0&&i<tabla.Rows.Count){tabla.CurrentCell=tabla.Rows[i].Cells[0];Seleccionar();}}
  void Cargar(){using(var c=Base.Abrir())using(var q=new SqlCommand("SELECT * FROM "+entidad+" WHERE Codigo LIKE @b OR Nombre LIKE @b ORDER BY Id",c)){q.Parameters.Add("@b",SqlDbType.NVarChar,400).Value="%"+buscar.Text.Trim()+"%";var d=new DataTable();using(var a=new SqlDataAdapter(q))a.Fill(d);tabla.DataSource=d;}estado.Text=tabla.Rows.Count+" registros";}
  void Seleccionar(){if(tabla.CurrentRow==null)return;var c=tabla.CurrentRow.Cells;id=Convert.ToInt32(c["Id"].Value);codigo.Text=c["Codigo"].Value.ToString();nombre.Text=c["Nombre"].Value.ToString();if(EsMateria)uv.Value=Math.Min(uv.Maximum,Math.Max(uv.Minimum,Convert.ToDecimal(c["UV"].Value)));estado.Text=(Indice()+1)+" de "+tabla.Rows.Count;}
  void Guardar(){if(string.IsNullOrWhiteSpace(codigo.Text)||string.IsNullOrWhiteSpace(nombre.Text)||codigo.Text.Length>25||nombre.Text.Length>100){MessageBox.Show("Revise código y nombre.");return;}string sql=id==0?"INSERT INTO "+entidad+" (Codigo,Nombre"+(EsMateria?",UV":"")+") VALUES (@c,@n"+(EsMateria?",@uv":"")+")":"UPDATE "+entidad+" SET Codigo=@c,Nombre=@n"+(EsMateria?",UV=@uv":"")+" WHERE Id=@id";using(var c=Base.Abrir())using(var q=new SqlCommand(sql,c)){q.Parameters.Add("@c",SqlDbType.NVarChar,25).Value=codigo.Text.Trim();q.Parameters.Add("@n",SqlDbType.NVarChar,100).Value=nombre.Text.Trim();q.Parameters.Add("@id",SqlDbType.Int).Value=id;if(EsMateria)q.Parameters.Add("@uv",SqlDbType.Int).Value=(int)uv.Value;q.ExecuteNonQuery();}id=0;codigo.Clear();nombre.Clear();Cargar();}
  void Eliminar(){if(id==0)return;if(MessageBox.Show("¿Eliminar registro?","Confirmación",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;using(var c=Base.Abrir())using(var q=new SqlCommand("DELETE FROM "+entidad+" WHERE Id=@id",c)){q.Parameters.Add("@id",SqlDbType.Int).Value=id;q.ExecuteNonQuery();}id=0;codigo.Clear();nombre.Clear();Cargar();}
 }
}
