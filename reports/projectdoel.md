# Projectdoelen - MDE

## Beschrijving

Het hoofddoel van de app is om eenvoudig je collectie van manga’s en light novels te bekijken en beheren.  

De app lost het probleem op dat veel mensen vandaag spreadsheets of enkel websites gebruiken om bij te houden wat ze gelezen of in bezit hebben. Dit is vaak omslachtig en niet gebruiksvriendelijk.  

**Doelgroep:**  
Mensen met een grote collectie manga’s en/of light novels die dit eenvoudig willen beheren zonder spreadsheet-expert te zijn.  

**Gebruiksscenario’s:**  

- Gebruikers voegen één of meerdere volumes van een serie toe en updaten later welke delen ze bezitten.  
- Met de ingebouwde AniList-knop kan info automatisch opgehaald worden op basis van een titel; het formulier wordt dan grotendeels ingevuld (manueel aanpassen blijft mogelijk).  
- Voor wie al een spreadsheet gebruikt: deze kan geïmporteerd of geëxporteerd worden. Import kan op twee manieren:  
  - **Simpele import**: enkel de kolommen *Title*, *Amount*, *Category* en *Completed*.  
    - *Title*: de naam van het boek  
    - *Amount*: hoeveel volumes in bezit  
    - *Category*: manga of light novel  
    - *Completed*: of de volledige serie compleet is  

## Online strategie

- [x] Online CRUD operaties met een Backend Service (Firebase Auth)  
- [x] Online Fetch, Offline CRUD (AniList API)  
- [ ] Offline CRUD, Online Push  
- [ ] Online CRUD operaties met eigen REST API  
- [ ] Andere, namelijk:  

## Mobile features

- [x] Platformintegraties  
      - File opslaan (FileSavePicker, SAF)  
      - File/media picker (afbeelding selectie)  
- [ ] Push notifications  
- [ ] 2D Graphics  
- [x] Authentication en Authorization (Firebase Auth)  
- [ ] Native Communication  
- [ ] Native Speech to Text  
- [ ] Cross-platform Native Plugin  
- [x] Andere, namelijk:  
      - Bestandsbeheer (import/export CSV)  
      - Media-integratie (cover uploads)  

## Wireframes

### MainPage

![MainPage](wireframes/MainPage.png)

### Nav Menu

![NavMenu](wireframes/navmenu.png)

### AddBookPage

![AddBookPage1](wireframes/addbookpagepart1.png)  
![AddBookPage2](wireframes/addbookpagepart2.png)

### CollectionPage

![CollectionPageListView](wireframes/collectionpagelistview.png)  
![CollectionPageTileView](wireframes/collectionpagetileview.png)

### StatsPage

![StatsPage1](wireframes/statspagepart1.png)  
![StatsPage2](wireframes/statspagepart2.png)

### Import & Export Page

![ImportExportPage1](wireframes/importexportpart1.png)  
![ImportExportPage2](wireframes/importexportpart2.png)

### BookDetail Page

![BookDetailPage1](wireframes/bookdetailpart1.png)  
![BookDetailPage2](wireframes/bookdetailpart2.png)

### BookDetail Edit Page

![BookDetailEditPage1](wireframes/bookdetailedit.png)

### ProfilePage

![ProfilePage](wireframes/profilepage.png)

### Profile Edit Page

![ProfileEditPage](wireframes/editprofilepage.png)
