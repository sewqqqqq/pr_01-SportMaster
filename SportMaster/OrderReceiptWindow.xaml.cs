using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using SportMaster.Models;

namespace SportMaster;

public partial class OrderReceiptWindow : Window
{
    private readonly OrderReceiptInfo _receipt;

    public OrderReceiptWindow(OrderReceiptInfo receipt)
    {
        _receipt = receipt;
        InitializeComponent();
        Loaded += OrderReceiptWindow_Loaded;
    }

    private void OrderReceiptWindow_Loaded(object sender, RoutedEventArgs e)
    {
        ReceiptGrid.ItemsSource = _receipt.Items;
        OrderInfoText.Text = $"№ {_receipt.OrderId} от {_receipt.OrderDate:dd.MM.yyyy HH:mm}";
        ClientInfoText.Text = $"Клиент: {_receipt.ClientName}";
        TotalText.Text = $"Итого: {_receipt.Total:0.00} руб.";
        DiscountText.Text = $"Скидка: {_receipt.Discount:0.00} руб.";
        PickUpText.Text = $"Пункт выдачи: {_receipt.PickUpAddress}";
        DeliveryText.Text = $"Срок доставки: {_receipt.DeliveryDate:dd.MM.yyyy}";
        CodeText.Text = _receipt.Code.ToString();
    }

    private void SavePdfButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var queue = FindPdfQueue();
            if (queue is null)
            {
                MessageBox.Show(
                    "В системе не найден принтер Microsoft Print to PDF.",
                    "SportMaster",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var dialog = new PrintDialog
            {
                PrintQueue = queue,
                PrintTicket = queue.DefaultPrintTicket
            };

            var document = BuildDocument();
            dialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, $"Талон заказа №{_receipt.OrderId}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "SportMaster", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private static PrintQueue? FindPdfQueue()
    {
        var server = new LocalPrintServer();
        return server.GetPrintQueues()
            .FirstOrDefault(queue => queue.Name.Contains("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase));
    }

    private FlowDocument BuildDocument()
    {
        var document = new FlowDocument
        {
            FontFamily = new System.Windows.Media.FontFamily("Segoe UI"),
            FontSize = 13,
            PagePadding = new Thickness(36),
            ColumnWidth = double.PositiveInfinity
        };

        document.Blocks.Add(new Paragraph(new Run("ТАЛОН ЗАКАЗА"))
        {
            FontSize = 22,
            FontWeight = FontWeights.Bold,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 12)
        });

        document.Blocks.Add(new Paragraph(new Run($"№ {_receipt.OrderId} от {_receipt.OrderDate:dd.MM.yyyy HH:mm}"))
        {
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 4)
        });

        document.Blocks.Add(new Paragraph(new Run($"Клиент: {_receipt.ClientName}"))
        {
            Margin = new Thickness(0, 0, 0, 4)
        });

        document.Blocks.Add(new Paragraph(new Run($"Пункт выдачи: {_receipt.PickUpAddress}"))
        {
            Margin = new Thickness(0, 0, 0, 4)
        });

        document.Blocks.Add(new Paragraph(new Run($"Срок доставки: {_receipt.DeliveryDate:dd.MM.yyyy}"))
        {
            Margin = new Thickness(0, 0, 0, 4)
        });

        document.Blocks.Add(new Paragraph(new Run($"Код получения: {_receipt.Code}"))
        {
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 12)
        });

        var table = new Table();
        table.Columns.Add(new TableColumn { Width = new GridLength(240) });
        table.Columns.Add(new TableColumn { Width = new GridLength(80) });
        table.Columns.Add(new TableColumn { Width = new GridLength(120) });

        var group = new TableRowGroup();
        table.RowGroups.Add(group);

        group.Rows.Add(new TableRow());
        var headerRow = group.Rows[0];
        headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Товар"))) { FontWeight = FontWeights.Bold, Background = System.Windows.Media.Brushes.LightGray });
        headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Кол-во"))) { FontWeight = FontWeights.Bold, Background = System.Windows.Media.Brushes.LightGray });
        headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Сумма"))) { FontWeight = FontWeights.Bold, Background = System.Windows.Media.Brushes.LightGray });

        foreach (var item in _receipt.Items)
        {
            var row = new TableRow();
            row.Cells.Add(new TableCell(new Paragraph(new Run(item.Name))));
            row.Cells.Add(new TableCell(new Paragraph(new Run(item.Quantity.ToString())) { TextAlignment = TextAlignment.Center }));
            row.Cells.Add(new TableCell(new Paragraph(new Run($"{item.LineTotal:0.00} руб.")) { TextAlignment = TextAlignment.Right }));
            group.Rows.Add(row);
        }

        document.Blocks.Add(table);

        document.Blocks.Add(new Paragraph(new Run($"Итого: {_receipt.Total:0.00} руб."))
        {
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 12, 0, 2)
        });

        document.Blocks.Add(new Paragraph(new Run($"Скидка: {_receipt.Discount:0.00} руб.")));

        return document;
    }
}
