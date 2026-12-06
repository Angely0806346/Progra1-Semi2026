using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
namespace Conversiones {
public class Ejercicios : Form {
 public Ejercicios(){
 Text="Ejercicios de programación"; ClientSize=new Size(690,430); StartPosition=FormStartPosition.CenterScreen;
 var tabs=new TabControl{Dock=DockStyle.Fill}; Controls.Add(tabs);
 var saludo=Pagina(tabs,"Saludo"); var nombre=Entrada(saludo,"Nombre",20,20); var sr=Salida(saludo,125); Boton(saludo,"Saludar",20,85,()=>sr.Text=string.IsNullOrWhiteSpace(nombre.Text)?"Ingrese su nombre.":"¡Hola, "+nombre.Text.Trim()+"!");
 Calculadora(tabs,"Suma",0); Calculadora(tabs,"RadioButton",1); Calculadora(tabs,"ComboBox",2);
 var edad=Pagina(tabs,"Condiciones");var n=Entrada(edad,"Edad",20,20);var er=Salida(edad,140);
 Boton(edad,"Clasificar",20,90,()=>{int x;if(!int.TryParse(n.Text,out x)||x<0||x>120){er.Text="Edad inválida.";return;}string grupo;if(x<13)grupo="Niñez";else if(x<18)grupo="Adolescencia";else if(x<60)grupo="Adultez";else grupo="Adulto mayor";er.Text=grupo+" | "+(x>=18?"Mayor de edad":"Menor de edad");});
 var ciclos=Pagina(tabs,"Ciclos");var desde=Entrada(ciclos,"Desde",20,20);var hasta=Entrada(ciclos,"Hasta",220,20);var paso=Entrada(ciclos,"Incremento",420,20);desde.Text="1";hasta.Text="10";paso.Text="1";var cr=Salida(ciclos,145);
 Action<int> ejecutar=modo=>{int a,b,p;if(!int.TryParse(desde.Text,out a)||!int.TryParse(hasta.Text,out b)||!int.TryParse(paso.Text,out p)||p<=0||a>b||((long)b-a)/p>500){cr.Text="Revise el rango y el incremento (máximo 501 valores).";return;}var valores=new List<long>();long i=a;if(modo==0){while(i<=b){valores.Add(i);i+=p;}}else if(modo==1){do{valores.Add(i);i+=p;}while(i<=b);}else{for(long j=a;j<=b;j+=p)valores.Add(j);}cr.Text=string.Join(", ",valores);};
 Boton(ciclos,"while",20,90,()=>ejecutar(0));Boton(ciclos,"do while",155,90,()=>ejecutar(1));Boton(ciclos,"for",290,90,()=>ejecutar(2));
 var matriz=Pagina(tabs,"Matrices");var cantidad=Entrada(matriz,"Cantidad",20,20);var origen=new ComboBox{Left=220,Top=45,Width=160,DropDownStyle=ComboBoxStyle.DropDownList};var destino=new ComboBox{Left=400,Top=45,Width=160,DropDownStyle=ComboBoxStyle.DropDownList};string[] unidades={"Metro","Centímetro","Kilómetro","Milímetro"};origen.Items.AddRange(unidades);destino.Items.AddRange(unidades);origen.SelectedIndex=0;destino.SelectedIndex=1;matriz.Controls.AddRange(new Control[]{origen,destino,new Label{Text="Origen",Left=220,Top=20},new Label{Text="Destino",Left=400,Top=20}});var mr=Salida(matriz,145);
 double[] baseMetros={1,.01,1000,.001};double[,] factores=new double[4,4];for(int i=0;i<4;i++)for(int j=0;j<4;j++)factores[i,j]=baseMetros[i]/baseMetros[j];
 Boton(matriz,"Convertir",20,90,()=>{double x;if(!double.TryParse(cantidad.Text,out x)||double.IsNaN(x)||double.IsInfinity(x)){mr.Text="Cantidad inválida.";return;}double res=x*factores[origen.SelectedIndex,destino.SelectedIndex];mr.Text=double.IsInfinity(res)?"Resultado fuera de rango":res.ToString("G10")+" "+destino.Text;});
 }
 static TabPage Pagina(TabControl t,string nombre){var p=new TabPage(nombre){BackColor=Color.White};t.TabPages.Add(p);return p;}
 static TextBox Entrada(Control p,string titulo,int x,int y){p.Controls.Add(new Label{Text=titulo,Left=x,Top=y,Width=170});var t=new TextBox{Left=x,Top=y+25,Width=170};p.Controls.Add(t);return t;}
 static Label Salida(Control p,int y){var l=new Label{Left=20,Top=y,Width=620,Height=175,Font=new Font("Segoe UI",12)};p.Controls.Add(l);return l;}
 static void Boton(Control p,string texto,int x,int y,Action accion){var b=new Button{Text=texto,Left=x,Top=y,Width=125,Height=32};b.Click+=(s,e)=>accion();p.Controls.Add(b);}
 static void Calculadora(TabControl tabs,string titulo,int modo){
 var p=Pagina(tabs,titulo);var a=Entrada(p,"Primer número",20,20);var b=Entrada(p,"Segundo número",220,20);var r=Salida(p,220);
 var combo=new ComboBox{Left=20,Top=90,Width=180,DropDownStyle=ComboBoxStyle.DropDownList};string[] ops={"Sumar","Restar","Multiplicar","Dividir"};combo.Items.AddRange(ops);combo.SelectedIndex=0;
 var grupo=new GroupBox{Text="Operación",Left=20,Top=85,Width=560,Height=65};var radios=new List<RadioButton>();for(int i=0;i<4;i++){var radio=new RadioButton{Text=ops[i],Left=12+i*135,Top=25,Width=130,Checked=i==0};radios.Add(radio);grupo.Controls.Add(radio);}
 if(modo==1)p.Controls.Add(grupo);if(modo==2)p.Controls.Add(combo);
 Boton(p,"Calcular",20,160,()=>{decimal x,y;if(!decimal.TryParse(a.Text,out x)||!decimal.TryParse(b.Text,out y)){r.Text="Ingrese dos números válidos.";return;}int op=modo==0?0:modo==1?radios.FindIndex(z=>z.Checked):combo.SelectedIndex;try{decimal res;switch(op){case 1:res=x-y;break;case 2:res=x*y;break;case 3:if(y==0){r.Text="No se puede dividir entre cero.";return;}res=x/y;break;default:res=x+y;break;}r.Text="Resultado: "+res;}catch(OverflowException){r.Text="Resultado fuera de rango.";}});}
}
}