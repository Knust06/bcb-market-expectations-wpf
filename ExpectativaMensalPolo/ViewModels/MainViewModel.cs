using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ExpectativaMensalPolo.Models;
using ExpectativaMensalPolo.Services;
using ExpectativaMensalPolo.Helpers;
using Microsoft.Win32;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Windows;

namespace ExpectativaMensalPolo.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        #region Properties and Service
        private readonly ApiService _apiService;
        private DateTime _dataInicio;
        private DateTime _dataFim;
        private Indicador _indicadorSelecionado;
        private ObservableCollection<Expectativa> _expectativas;
        private PlotModel _plotModel;
        private int _requestVersion;
        private string _resultIndicator = string.Empty;
        public ObservableCollection<Indicador> Indicadores { get; }
        public ObservableCollection<Expectativa> Expectativas
        {
            get => _expectativas;
            set
            {
                _expectativas = value;
                OnPropertyChanged();
            }
        }

        public DateTime DataInicio
        {
            get => _dataInicio;
            set
            {
                if (value <= DateTime.Now)
                {
                    if (_dataInicio != value) _requestVersion++;
                    _dataInicio = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime DataFim
        {
            get => _dataFim;
            set
            {
                if (value <= DateTime.Now)
                {
                    if (_dataFim != value) _requestVersion++;
                    _dataFim = value;
                    OnPropertyChanged();
                }
            }
        }

        public Indicador IndicadorSelecionado
        {
            get => _indicadorSelecionado;
            set
            {
                if (_indicadorSelecionado != value) _requestVersion++;
                _indicadorSelecionado = value;
                OnPropertyChanged();
            }
        }

        public PlotModel PlotModel
        {
            get => _plotModel;
            set
            {
                _plotModel = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructor
        public MainViewModel()
        {
            _apiService = new ApiService();
            Indicadores = new ObservableCollection<Indicador>
            {
                new Indicador { Nome = "Selecione o Indicador..." },
                new Indicador { Nome = "IPCA" },
                new Indicador { Nome = "IGP-M" },
                new Indicador { Nome = "Selic" }
            };
            DataInicio = DateTime.Now.AddMonths(-1);
            DataFim = DateTime.Now;
            IndicadorSelecionado = Indicadores[0];
            BuscarExpectativasCommand = new RelayCommand(async (param) => await BuscarExpectativas());
            ExportarCsvCommand = new RelayCommand((param) => ExportarCsv());
            InitializePlotModel();
        }
        #endregion

        #region Commands
        public ICommand BuscarExpectativasCommand { get; }
        public ICommand ExportarCsvCommand { get; }
        #endregion

        private void InitializePlotModel()
        {
            PlotModel = new PlotModel { Title = "Expectativa Mensal" };
            PlotModel.Axes.Add(new DateTimeAxis { Position = AxisPosition.Bottom, StringFormat = "yyyy-MM-dd" });
            PlotModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left });
        }

        private async Task BuscarExpectativas()
        {
            var version = ++_requestVersion;
            if (IndicadorSelecionado == null || IndicadorSelecionado.Nome == "Selecione o Indicador...")
            {
                MessageBox.Show("Por favor, selecione um indicador válido.", "Informação");
                return;
            }
            if (DataInicio.Date > DataFim.Date)
            {
                MessageBox.Show("A data inicial deve ser anterior ou igual à data final.", "Informação");
                return;
            }

            var indicator = IndicadorSelecionado.Nome;
            var start = DataInicio;
            var end = DataFim;
            try
            {
                var expectativas = await _apiService.ObterExpectativasAsync(indicator, start, end);
                if (version != _requestVersion) return;
                _resultIndicator = indicator;
                Expectativas = new ObservableCollection<Expectativa>(expectativas);
                AtualizarGrafico();
            }
            catch (Exception ex)
            {
                if (version == _requestVersion)
                    MessageBox.Show($"Não foi possível consultar a API do Banco Central: {ex.Message}", "Erro");
            }
        }

        private void AtualizarGrafico()
        {
            // Cada data traz uma linha por mês de referência (ou reunião do Copom) e por base de cálculo.
            // O gráfico segue uma única referência: a que aparece em mais datas do período, na base 0.
            static string Referencia(Expectativa e) => e.Reuniao ?? e.DataReferencia;
            var linhas = Expectativas.Where(e => e.BaseCalculo == 0).ToList();
            var referencia = linhas
                .GroupBy(Referencia)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            var series = new LineSeries
            {
                Title = referencia == null ? _resultIndicator : $"{_resultIndicator} · referência {referencia}",
                MarkerType = MarkerType.Circle
            };

            foreach (var ponto in linhas.Where(e => Referencia(e) == referencia).OrderBy(e => e.Data))
            {
                series.Points.Add(new DataPoint(DateTimeAxis.ToDouble(ponto.Data), ponto.Media));
            }

            PlotModel.Series.Clear();
            PlotModel.Series.Add(series);
            PlotModel.InvalidatePlot(true);
        }

        private void ExportarCsv()
        {
            if (Expectativas == null || Expectativas.Count == 0)
            {
                return;
            }

            var expectations = Expectativas.ToArray();
            var indicator = _resultIndicator;
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"Expectativas-{indicator}.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                var csv = new StringBuilder();
                csv.AppendLine("Indicador,Data,DataReferencia,Reuniao,Media,Mediana,DesvioPadrao,Minimo,Maximo,NumeroRespondentes,BaseCalculo");

                foreach (var expectativa in expectations)
                {
                    // Cultura invariante: no Windows pt-BR, 4,5 viraria duas colunas.
                    csv.AppendLine(FormattableString.Invariant($"{expectativa.Indicador},{expectativa.Data:yyyy-MM-dd},{expectativa.DataReferencia},{expectativa.Reuniao},{expectativa.Media},{expectativa.Mediana},{expectativa.DesvioPadrao},{expectativa.Minimo},{expectativa.Maximo},{expectativa.NumeroRespondentes},{expectativa.BaseCalculo}"));
                }

                File.WriteAllText(saveFileDialog.FileName, csv.ToString());
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
