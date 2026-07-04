using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using ClosedXML.Excel;

namespace FormsProdut
{
    public partial class Form1 : Form
    {
        private readonly BindingList<ProductView> _previewList = new BindingList<ProductView>();

        public Form1()
        {
            InitializeComponent();
            dgvPreview.DataSource = _previewList;
        }

        private void btnSelecionarXml_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Arquivos XML (*.xml)|*.xml|Todos os arquivos (*.*)|*.*";
                dlg.Title = "Selecione um arquivo XML de NFe";
                dlg.Multiselect = false;

                if (dlg.ShowDialog() != DialogResult.OK) return;

                lblCaminhoXml.Text = dlg.FileName;
                try
                {
                    var products = ParseNfeProducts(dlg.FileName);
                    PopulatePreview(products);
                    ValidateAndMark(_previewList);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao processar XML: " + ex.Message, "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            ValidateAndMark(_previewList);
            MessageBox.Show("Validação concluída.", "Validação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            var validProducts = _previewList.Where(p => p.IsValid).Select(p => p.ToProductModel()).ToList();
            if (!validProducts.Any())
            {
                MessageBox.Show("Não há produtos válidos para exportar.", "Exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "Produtos_NFe.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                ExportProductsToXlsx(validProducts, sfd.FileName);
                MessageBox.Show("Arquivo gerado com sucesso:\n" + sfd.FileName, "Concluído",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PopulatePreview(List<ProductModel> products)
        {
            _previewList.Clear();
            foreach (var p in products)
                _previewList.Add(new ProductView(p));
        }

        private void ValidateAndMark(IEnumerable<ProductView> items)
        {
            foreach (var item in items)
            {
                var errors = new List<string>();

                if (string.IsNullOrWhiteSpace(item.Codigo))
                    errors.Add("Código ausente.");
                if (string.IsNullOrWhiteSpace(item.Descricao))
                    errors.Add("Descrição ausente.");
                if (!TryParseDecimal(item.Quantidade, out decimal qtd) || qtd <= 0)
                    errors.Add("Quantidade inválida ou zero.");
                if (!TryParseDecimal(item.ValorUnitario, out decimal vu) || vu < 0)
                    errors.Add("Valor unitário inválido.");
                if (!TryParseDecimal(item.ValorTotal, out decimal vt) || vt < 0)
                    errors.Add("Valor total inválido.");
                if (!string.IsNullOrWhiteSpace(item.NCM) && item.NCM.Length != 8)
                    errors.Add("NCM deve ter 8 dígitos (ou vazio).");
                if (!string.IsNullOrWhiteSpace(item.CodigoBarra) && !item.CodigoBarra.All(char.IsDigit))
                    errors.Add("Código de barras contém caracteres não numéricos.");
                if (!string.IsNullOrWhiteSpace(item.CFOP) && !item.CFOP.All(char.IsDigit))
                    errors.Add("CFOP inválido (deve ser numérico).");

                item.IsValid = !errors.Any();
                item.ValidationMessage = errors.Any() ? string.Join(" | ", errors) : "OK";
            }

            dgvPreview.Refresh();
        }

        private bool TryParseDecimal(string s, out decimal result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;
            var normalized = s.Replace(",", ".").Trim();
            return decimal.TryParse(normalized,
                       NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                       CultureInfo.InvariantCulture, out result)
                   || decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out result);
        }

        private List<ProductModel> ParseNfeProducts(string xmlPath)
        {
            XDocument doc = XDocument.Load(xmlPath);
            var dets = doc.Descendants().Where(x =>
                x.Name.LocalName.Equals("det", StringComparison.OrdinalIgnoreCase));
            var products = new List<ProductModel>();

            foreach (var det in dets)
            {
                var prod = det.Descendants().FirstOrDefault(x =>
                    x.Name.LocalName.Equals("prod", StringComparison.OrdinalIgnoreCase));
                if (prod == null) continue;

                var imposto = det.Descendants().FirstOrDefault(x =>
                    x.Name.LocalName.Equals("imposto", StringComparison.OrdinalIgnoreCase));

                string GetVal(XElement parent, string localName)
                {
                    var el = parent?.Descendants().FirstOrDefault(x =>
                        x.Name.LocalName.Equals(localName, StringComparison.OrdinalIgnoreCase));
                    return el?.Value?.Trim() ?? string.Empty;
                }

                XElement icmsDetail = imposto?.Descendants().FirstOrDefault(x =>
                    x.Name.LocalName.StartsWith("ICMS", StringComparison.OrdinalIgnoreCase) && x.Elements().Any());
                XElement ipiDetail = imposto?.Descendants().FirstOrDefault(x =>
                    x.Name.LocalName.StartsWith("IPI", StringComparison.OrdinalIgnoreCase) && x.Elements().Any());
                XElement pisDetail = imposto?.Descendants().FirstOrDefault(x =>
                    x.Name.LocalName.StartsWith("PIS", StringComparison.OrdinalIgnoreCase) && x.Elements().Any());
                XElement cofinsDetail = imposto?.Descendants().FirstOrDefault(x =>
                    x.Name.LocalName.StartsWith("COFINS", StringComparison.OrdinalIgnoreCase) && x.Elements().Any());

                var model = new ProductModel
                {
                    Codigo = GetVal(prod, "cProd"),
                    CodigoBarra = GetVal(prod, "cEAN"),
                    Descricao = GetVal(prod, "xProd"),
                    NCM = GetVal(prod, "NCM"),
                    Unidade = GetVal(prod, "uCom"),
                    Quantidade = GetVal(prod, "qCom"),
                    ValorUnitario = GetVal(prod, "vUnCom"),
                    ValorTotal = GetVal(prod, "vProd"),
                    CFOP = GetVal(prod, "CFOP"),

                    ICMS_CST_CSOSN = icmsDetail != null
                        ? (icmsDetail.Element(icmsDetail.Name.Namespace + "CST")?.Value
                           ?? icmsDetail.Element(icmsDetail.Name.Namespace + "CSOSN")?.Value
                           ?? string.Empty)
                        : string.Empty,
                    ICMS_vBC = icmsDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("vBC", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                    ICMS_vICMS = icmsDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("vICMS", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,

                    IPI_CST = ipiDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("CST", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                    IPI_vBC = ipiDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("vBC", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                    IPI_vIPI = ipiDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("vIPI", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,

                    PIS_CST = pisDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("CST", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                    PIS_vPIS = pisDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("vPIS", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,

                    COFINS_CST = cofinsDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("CST", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                    COFINS_vCOFINS = cofinsDetail?.Descendants().FirstOrDefault(x => x.Name.LocalName.Equals("vCOFINS", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                };

                products.Add(model);
            }

            return products;
        }

        private void ExportProductsToXlsx(List<ProductModel> products, string path)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Produtos");

                var headers = new[]
                {
                    "Código","Código de Barras","Descrição","NCM","CFOP","Unidade",
                    "Quantidade","Valor Unitário","Valor Total",
                    "ICMS CST/CSOSN","ICMS vBC","ICMS vICMS",
                    "IPI CST","IPI vBC","IPI vIPI",
                    "PIS CST","PIS vPIS",
                    "COFINS CST","COFINS vCOFINS"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                }

                for (int r = 0; r < products.Count; r++)
                {
                    var p = products[r];
                    int row = r + 2;
                    ws.Cell(row, 1).Value = p.Codigo;
                    ws.Cell(row, 2).Value = p.CodigoBarra;
                    ws.Cell(row, 3).Value = p.Descricao;
                    ws.Cell(row, 4).Value = p.NCM;
                    ws.Cell(row, 5).Value = p.CFOP;
                    ws.Cell(row, 6).Value = p.Unidade;
                    ws.Cell(row, 7).Value = p.Quantidade;
                    ws.Cell(row, 8).Value = p.ValorUnitario;
                    ws.Cell(row, 9).Value = p.ValorTotal;
                    ws.Cell(row, 10).Value = p.ICMS_CST_CSOSN;
                    ws.Cell(row, 11).Value = p.ICMS_vBC;
                    ws.Cell(row, 12).Value = p.ICMS_vICMS;
                    ws.Cell(row, 13).Value = p.IPI_CST;
                    ws.Cell(row, 14).Value = p.IPI_vBC;
                    ws.Cell(row, 15).Value = p.IPI_vIPI;
                    ws.Cell(row, 16).Value = p.PIS_CST;
                    ws.Cell(row, 17).Value = p.PIS_vPIS;
                    ws.Cell(row, 18).Value = p.COFINS_CST;
                    ws.Cell(row, 19).Value = p.COFINS_vCOFINS;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(path);
            }
        }
    }
}