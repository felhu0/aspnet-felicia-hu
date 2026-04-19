# Gym Application

Detta projekt är en webbapplikation för ett gym, byggd i **ASP.NET Core MVC**. Syftet med applikationen är att ge användare en enkel och tydlig portal där de kan registrera ett konto, logga in, hantera sitt medlemskap, se tillgängliga pass och boka eller avboka träningspass.

Projektet är utvecklat som en fullstacklösning där både presentation, affärslogik och datalagring samverkar i en strukturerad arkitektur. Applikationen använder **ASP.NET Core Identity** för autentisering och behörighetshantering, samt **Entity Framework Core** för datalagring enligt **Code First**-principen.

Applikationen innehåller funktioner för:

- registrering, inloggning och utloggning
- hantering av användarkonto och medlemskap
- visning av tillgängliga pass
- bokning och avbokning av pass
- en personlig sida där användaren kan se sitt medlemskap och sina bokningar
- adminfunktioner för att hantera pass

## Starta projektet

### Konfiguration

Projektet kan köras i två olika miljöer:

- **Development** använder SQLite in-memory
- **Production** använder SQL Server

För att GitHub-inloggning ska fungera behöver du ange följande värden lokalt i `appsettings.json` :

- `Authentication:GitHub:ClientId`
- `Authentication:GitHub:ClientSecret`

Om du också vill använda en förvald adminanvändare behöver du ange:

- `DefaultAdmin:Password`
