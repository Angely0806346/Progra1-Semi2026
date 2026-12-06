using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
namespace Estadistica {
static class Program {
[STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Ventana());}
}
public class Ventana : Form { public Ventana(){ Text="Estadística descriptiva"; ClientSize=new Size(505,340); StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(240,245,250);
var a=new TextBox{Left=20,Top=55,Width=450}; var r=new Label{Left=20,Top=145,Width=450,Height=100}; var c=new Button{Text="Calcular",Left=20,Top=95,Width=120}; c.Click+=(s,e)=>{try{var n=a.Text.Split(new[]{' ',';',','},StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).OrderBy(v=>v).ToArray(); if(n.Length==0){r.Text="Ingrese valores";return;} double med=n.Length%2==1?n[n.Length/2]:((double)n[n.Length/2-1]+n[n.Length/2])/2; r.Text="Media: "+n.Average()+"\nMediana: "+med+"\nMínimo: "+n.Min()+"\nMáximo: "+n.Max();}catch(FormatException){r.Text="Ingrese números enteros";}catch(OverflowException){r.Text="Número fuera de rango";}}; Controls.AddRange(new Control[]{new Label{Text="Ingrese números enteros separados por espacios",Left=20,Top=25,Width=450},a,c,r});
}}
}
