using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using _67pr4.Rent_mail;
namespace _67pr4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
		// Экземпляр класса для работы с БД
		Model1 database = new Model1();

// Список для загрузки в него изначальных (не изменённых) данных
List<Pavilion> pavilions = new List<Pavilion>();

		// Список для загрузки в него изменённых данных
		List<Pavilion> PavilionsChange = new List<Pavilion>();

		// Список для загрузки в него полей класса Pavilion
		List<string> pavilionsProp = new List<string>();
		private void loadStartData()//Загрузка данных списка в источник данных 
		{ }
		
		
			// Событие загрузки формы
private void MainForm_Load(object sender, EventArgs e)
		{
			// Загружаем данные из БД в оба списка (оригинальный и для изменений)
			PavilionsChange = pavilions = database.Pavilion.ToList();

			// Вызываем методы загрузки
			loadStartData();
			LoadDataCombo();
		}
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{ 
		}
		

			private void LoadDataCombo() // Загрузка данных в comboBoxOrderBy
		{
			// Загружаем названия свойств класса Pavilion
			pavilionsProp = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();

			// Удаляем два последних свойства (предположительно навигационные/связи)
			pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);

			// Загружаем полученный список свойств в comboBoxOrderBy
			comboBox1.DataSource = pavilionsProp;

			// Выбираем первый элемент в comboBoxOrderBy
			comboBox1.SelectedIndex = 0;
		}
		private void LoadOrder() // метод сортировки данных из списка
		{
			// (условие) если checkBoxDesc поле Checked имеет значение true -->
			PavilionsChange = checkBox1.Checked ?
			//присваивается это значение списка -->
			PavilionsChange.OrderByDescending(p => p.GetType().GetProperties().First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList()
			//иначе это значение списка
			: PavilionsChange.OrderBy(p => p.GetType().GetProperties().First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList();
			loadStartData();// -- выполнение метода загрузки данных
		}

		//событие загрузки формы
		

		private void Data_changes(object sender, EventArgs e)
		{
			LoadOrder();//вызываем метод сортировки данных
		}

		//Это событие возникает, если Text свойство элемента textBoxStatus изменяется
		private void textBoxStatus_TextChanged(object sender, EventArgs e)
		{
			//поиск pavilions по списку где по ноле статус содержится текст из textBoxStatus
			PavilionsChange = pavilions.Where(x => x.Status.Contains(textBox1.Text)).ToList();
			//вызываем метод сортировки данных
			LoadOrder();
		}
	}
    }


