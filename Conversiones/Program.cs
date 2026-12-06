using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
namespace Conversiones {
static class Program {
[STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Ventana());}
}
public class Ventana : Form { public Ventana(){ Text="Conversor de longitud"; ClientSize=new Size(505,465); StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(240,245,250);
var a = new TextBox { Left=20,Top=55,Width=180 }; var b=new ComboBox {Left=215,Top=55,Width=160,DropDownStyle=ComboBoxStyle.DropDownList}; b.Items.AddRange(new object[]{"Metros a centímetros","Centímetros a metros","Kilómetros a metros","Metros a kilómetros"}); b.SelectedIndex=0; var r=new Label{Left=20,Top=145,Width=450,Height=40}; var c=new Button{Text="Convertir",Left=20,Top=95,Width=120}; c.Click+=(s,e)=>{decimal x; if(!decimal.TryParse(a.Text,out x)){r.Text="Cantidad inválida";return;} decimal[] f={100m,0.01m,1000m,0.001m}; try{r.Text="Resultado: "+(x*f[b.SelectedIndex]);}catch(OverflowException){r.Text="Cantidad demasiado grande";}}; Controls.AddRange(new Control[]{new Label{Text="Cantidad y tipo de conversión",Left=20,Top=25,Width=350},a,b,c,r});
var serie = new TextBox { Left=20, Top=245, Width=450 };
var salida = new Label { Left=20, Top=335, Width=450, Height=60 };
var pares = new Button { Text="Ordenar pares", Left=20, Top=285, Width=145 };
pares.Click += (s,e) => {
    try {
        var valores = serie.Text.Split(new[]{',',';',' '}, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        salida.Text = valores.Length==0 ? "Ingrese una serie." : "Pares: "+string.Join(", ", valores.Where(x=>x%2==0).OrderBy(x=>x));
    } catch (FormatException) { salida.Text="Use números enteros."; }
      catch (OverflowException) { salida.Text="Número fuera de rango."; }
};
Controls.AddRange(new Control[]{new Label{Text="Serie de números",Left=20,Top=215,Width=300},serie,pares,salida});
var ejercicios = new Button { Text="Más ejercicios", Left=20, Top=410, Width=160, Height=30 };
ejercicios.Click += (s,e) => { using(var ventana=new Ejercicios()) ventana.ShowDialog(this); };
Controls.Add(ejercicios);
}}
}
