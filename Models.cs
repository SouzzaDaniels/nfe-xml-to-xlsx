using System.ComponentModel;

namespace FormsProdut
{
    // Modelo de dados puro (vindo do XML)
    public class ProductModel
    {
        public string Codigo { get; set; }
        public string CodigoBarra { get; set; }
        public string Descricao { get; set; }
        public string NCM { get; set; }
        public string Unidade { get; set; }
        public string Quantidade { get; set; }
        public string ValorUnitario { get; set; }
        public string ValorTotal { get; set; }
        public string CFOP { get; set; }

        // ICMS
        public string ICMS_CST_CSOSN { get; set; }
        public string ICMS_vBC { get; set; }
        public string ICMS_vICMS { get; set; }

        // IPI
        public string IPI_CST { get; set; }
        public string IPI_vBC { get; set; }
        public string IPI_vIPI { get; set; }

        // PIS
        public string PIS_CST { get; set; }
        public string PIS_vPIS { get; set; }

        // COFINS
        public string COFINS_CST { get; set; }
        public string COFINS_vCOFINS { get; set; }
    }

    // Modelo de visualização (para o DataGridView, com validação)
    public class ProductView : INotifyPropertyChanged
    {
        private bool _isValid;
        private string _validationMessage;

        public string Codigo { get; set; }
        public string CodigoBarra { get; set; }
        public string Descricao { get; set; }
        public string NCM { get; set; }
        public string Unidade { get; set; }
        public string Quantidade { get; set; }
        public string ValorUnitario { get; set; }
        public string ValorTotal { get; set; }
        public string CFOP { get; set; }

        public string ICMS_CST_CSOSN { get; set; }
        public string ICMS_vBC { get; set; }
        public string ICMS_vICMS { get; set; }

        public string IPI_CST { get; set; }
        public string IPI_vBC { get; set; }
        public string IPI_vIPI { get; set; }

        public string PIS_CST { get; set; }
        public string PIS_vPIS { get; set; }

        public string COFINS_CST { get; set; }
        public string COFINS_vCOFINS { get; set; }

        public bool IsValid
        {
            get => _isValid;
            set { _isValid = value; OnPropertyChanged(nameof(IsValid)); }
        }

        public string ValidationMessage
        {
            get => _validationMessage;
            set { _validationMessage = value; OnPropertyChanged(nameof(ValidationMessage)); }
        }

        public ProductView(ProductModel m)
        {
            Codigo = m.Codigo;
            CodigoBarra = m.CodigoBarra;
            Descricao = m.Descricao;
            NCM = m.NCM;
            Unidade = m.Unidade;
            Quantidade = m.Quantidade;
            ValorUnitario = m.ValorUnitario;
            ValorTotal = m.ValorTotal;
            CFOP = m.CFOP;

            ICMS_CST_CSOSN = m.ICMS_CST_CSOSN;
            ICMS_vBC = m.ICMS_vBC;
            ICMS_vICMS = m.ICMS_vICMS;

            IPI_CST = m.IPI_CST;
            IPI_vBC = m.IPI_vBC;
            IPI_vIPI = m.IPI_vIPI;

            PIS_CST = m.PIS_CST;
            PIS_vPIS = m.PIS_vPIS;

            COFINS_CST = m.COFINS_CST;
            COFINS_vCOFINS = m.COFINS_vCOFINS;
        }

        // Converte de volta para ProductModel (usado no export)
        public ProductModel ToProductModel() => new ProductModel
        {
            Codigo = this.Codigo,
            CodigoBarra = this.CodigoBarra,
            Descricao = this.Descricao,
            NCM = this.NCM,
            Unidade = this.Unidade,
            Quantidade = this.Quantidade,
            ValorUnitario = this.ValorUnitario,
            ValorTotal = this.ValorTotal,
            CFOP = this.CFOP,

            ICMS_CST_CSOSN = this.ICMS_CST_CSOSN,
            ICMS_vBC = this.ICMS_vBC,
            ICMS_vICMS = this.ICMS_vICMS,

            IPI_CST = this.IPI_CST,
            IPI_vBC = this.IPI_vBC,
            IPI_vIPI = this.IPI_vIPI,

            PIS_CST = this.PIS_CST,
            PIS_vPIS = this.PIS_vPIS,

            COFINS_CST = this.COFINS_CST,
            COFINS_vCOFINS = this.COFINS_vCOFINS,
        };

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}