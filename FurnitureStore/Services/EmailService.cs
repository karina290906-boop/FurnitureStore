using MailKit.Net.Smtp;
using MimeKit;

namespace FurnitureStore.Services
{
    public class EmailService
    {
        public void SendEmail(
            string toEmail,
            string customerName,
            decimal total,
            string deliveryType,
            string paymentType,
            string address)
        {
            var email = new MimeMessage();

            email.From.Add(
                MailboxAddress.Parse(
                    "meblivmagazin37@gmail.com"));

            email.To.Add(
                MailboxAddress.Parse(toEmail));

            email.Subject =
                "Підтвердження замовлення - Магазин меблів";

            var builder = new BodyBuilder();

            builder.HtmlBody = $@"

<div style='
    max-width:800px;
    margin:auto;
    background:#f8f5f2;
    padding:40px;
    font-family:Arial;
    color:#2d2d2d;
'>

    <div style='
        background:white;
        border-radius:20px;
        padding:40px;
    '>

        <h1 style='
            text-align:center;
            color:#b8743c;
            margin-bottom:10px;
        '>
            Магазин меблів
        </h1>

        <h2 style='
            text-align:center;
            margin-bottom:15px;
        '>
            Дякуємо за ваше замовлення ❤️
        </h2>

        <p style='
            text-align:center;
            color:#777;
            font-size:16px;
            margin-bottom:40px;
        '>
            Ваше замовлення успішно оформлено.
        </p>

        <div style='
            background:#faf7f4;
            border-radius:16px;
            padding:30px;
            margin-bottom:30px;
        '>

            <h2 style='margin-bottom:25px;'>
                Інформація про замовлення
            </h2>

            <table style='
                width:100%;
                font-size:18px;
                border-collapse:collapse;
            '>

                <tr>
                    <td style='padding:12px 0; color:#888;'>
                        Ім'я
                    </td>

                    <td style='padding:12px 0;'>
                        {customerName}
                    </td>
                </tr>

                <tr>
                    <td style='padding:12px 0; color:#888;'>
                        Email
                    </td>

                    <td style='padding:12px 0;'>
                        {toEmail}
                    </td>
                </tr>

                <tr>
                    <td style='padding:12px 0; color:#888;'>
                        Сума
                    </td>

                    <td style='padding:12px 0; font-weight:bold;'>
                        {total} грн
                    </td>
                </tr>

                <tr>
                    <td style='padding:12px 0; color:#888;'>
                        Спосіб доставки
                    </td>

                    <td style='padding:12px 0;'>
                        {deliveryType}
                    </td>
                </tr>

                <tr>
                    <td style='padding:12px 0; color:#888;'>
                        Спосіб оплати
                    </td>

                    <td style='padding:12px 0;'>
                        {paymentType}
                    </td>
                </tr>

                <tr>
                    <td style='padding:12px 0; color:#888;'>
                        Адреса
                    </td>

                    <td style='padding:12px 0;'>
                        {address}
                    </td>
                </tr>

            </table>

        </div>

        {(paymentType == "Карта"
         ? $@"

        <div style='
            background:#fff3e8;
            border:2px solid #b8743c;
            border-radius:16px;
            padding:30px;
            margin-bottom:30px;
        '>

            <h2 style='
                color:#b8743c;
                margin-bottom:25px;
            '>
                Реквізити для оплати
            </h2>

            <p style='margin-bottom:15px;'>
                <b>IBAN:</b><br>
                UA213223130000026009000123456
            </p>


            <p style='margin-bottom:15px;'>
                <b>Отримувач:</b><br>
                ФОП Смолярчук Карина
            </p>

            <p style='margin-bottom:10px;'>
                Після оплати надішліть квитанцію у Viber:
            </p>

            <h2 style='color:#b8743c;'>
                +380999999999
            </h2>

        </div>

        "
         : "")}

        <div style='text-align:center;'>

            <a href='https://localhost:7129'
               style='
                    display:inline-block;
                    background:#b8743c;
                    color:white;
                    text-decoration:none;
                    padding:16px 35px;
                    border-radius:12px;
                    font-size:18px;
                    font-weight:bold;
               '>

                Перейти в магазин

            </a>

        </div>

        <p style='
            text-align:center;
            margin-top:40px;
            color:#999;
        '>
            © Магазин меблів
        </p>

    </div>

</div>
";

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            smtp.Connect(
                "smtp.gmail.com",
                587,
                MailKit.Security.SecureSocketOptions.StartTls);

            smtp.Authenticate(
                "meblivmagazin37@gmail.com",
                "xsspuwowhetuggcz");

            Console.WriteLine("Підключились до SMTP");

            try
            {
                try
                {
                    smtp.Send(email);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.ToString());
                }

                Console.WriteLine("Лист успішно відправлено");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ПОМИЛКА:");

                Console.WriteLine(ex.Message);

                Console.WriteLine(ex.ToString());
            }

            smtp.Disconnect(true);
        }
    }
}