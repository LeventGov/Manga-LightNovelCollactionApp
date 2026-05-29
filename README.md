# Whispering Codex

Deze mobiele applicatie is ontwikkeld als eindproject voor het vak **Mobile Development** in het graduaat. De app werd oorspronkelijk gebouwd om een overzichtelijke collectiebeheerder te worden voor manga’s en light novels.

**In de toekomst zal ik aan dit project verder werken door eerst alle verouderde (depricated) code op te lossen. Daarna pas ik features aan of verwijder ik onderdelen die specifiek waren voor de deliverables van de eindopdracht. Ook zal ik half-afgewerkte functionaliteiten volledig afwerken en optimaliseren zodat de app verder groeit voorbij het initiële eindwerk.**

---

Een mobiele applicatie om eenvoudig je collectie van manga’s en light novels te beheren en te visualiseren.  

---

## Projectbeschrijving

Het hoofddoel van de app is om eenvoudig je collectie van manga’s en light novels te bekijken en beheren.  

De app lost het probleem op dat veel mensen vandaag spreadsheets of enkel websites gebruiken om bij te houden wat ze gelezen of in bezit hebben. Dit is vaak omslachtig en niet gebruiksvriendelijk.  

### Doelgroep

Mensen met een grote collectie manga’s en/of light novels die dit eenvoudig willen beheren zonder spreadsheet-expert te zijn.  

### Gebruiksscenario’s

- Gebruikers voegen één of meerdere volumes van een serie toe en updaten later welke delen ze bezitten.  
- Met de ingebouwde AniList-knop kan info automatisch opgehaald worden op basis van een titel; het formulier wordt dan grotendeels ingevuld (manueel aanpassen blijft mogelijk).  
- Voor wie al een spreadsheet gebruikt: deze kan geïmporteerd of geëxporteerd worden. Import kan op twee manieren:  
  - **Simpele import**: enkel de kolommen *Title*, *Amount*, *Category* en *Completed*.  
    - *Title*: de naam van het boek  
    - *Amount*: hoeveel volumes in bezit  
    - *Category*: manga of light novel  
    - *Completed*: of de volledige serie compleet is  

---

## Extra info

Hier vind je alle nodige informatie om het project te kunnen uitvoeren.  

### Login

Voor testdoeleinden kan je inloggen met:  

- **Email:** `testing@gmail.com`  
- **Wachtwoord:** `Testing123`  

### API & Services

De app maakt gebruik van:  

- **Firebase Authentication** → voor login & registratie  
- **AniList API** → om series en metadata (zoals covers en titels) automatisch op te halen.

### Database

- **SQLite** → lokale opslag van collectie en instellingen  
- **CSV Import/Export** → voor eenvoudig beheer en migratie van collecties  

### Bestandsbeheer

- **FileSavePicker / Storage Access Framework (SAF)** → voor export  
- **File & Media Picker** → om CSV-bestanden of cover-afbeeldingen te selecteren  

---

## Features

- Beheer je collectie van manga’s en light novels  
- Automatisch invullen van serie-informatie via AniList API  
- Importeren & exporteren van je collectie via CSV  
- Upload en beheer covers voor je boeken  
- Inloggen en registreren met Firebase Auth  
- Lokale opslag in SQLite met offline mogelijkheden  

---

## Wireframes

Wireframes bevinden zich in [`/reports/wireframes`](./reports/wireframes).  

### Voorbeeld

![Startscherm](reports/wireframes/MainPage.png)

---

## Toekomstige uitbreidingen

- Mogelijkheid om push notifications te gebruiken (bijvoorbeeld reminders wnr er boeken zijn die half aangevuld zijn of lang zelfde aantall missing heeft.)  
- Statistieken- en visualisatiepagina’s met leesprogressie  
- Collectie online opslagen 

---

## Licentie

Dit project is ontwikkeld in het kader van **Mobile Development Essentials (MDE)**.  
Alle gebruikte externe services (Firebase, AniList API) zijn onderhevig aan hun eigen licentievoorwaarden.  

