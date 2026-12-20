# zinX – digitalni rođendanski nalog i kalkulator naplate

Funkcionalni prototip web aplikacije izrađen u sklopu završnog rada **„Uporaba GitHub Copilota u razvoju softvera”** (Fakultet organizacije i informatike, Varaždin, 2026., mentor doc. dr. sc. Marko Mijač).

## Problem

U zabavnom centru Amazinga podaci o rođendanima (broj djece, čarape, hrana, torte, dodatne opcije, polog) bilježili su se na papirnatim obrascima, a recepcija je iznos za naplatu računala ručno i prepisivala stavke u blagajnički sustav Remaris. Takav način rada sklon je pogreškama: stavke se zaborave, krivo prepišu ili krivo izračunaju.

zinX zamjenjuje papirnati nalog digitalnim. Animator unosi podatke o rođendanu, recepcija ih odmah vidi, a aplikacija sama izračunava iznos za naplatu i raspodjelu stavki za unos u Remaris.

> zinX ne zamjenjuje naplatni sustav i ne provodi fiskalizaciju – priprema podatke koje recepcija ručno unosi u Remaris.

## Funkcionalnosti

**Prijava**
- prijava odabirom uloge i četveroznamenkastim PIN-om
- PIN-ovi se u bazi spremaju kao hash vrijednosti, ne kao običan tekst

**Animator**
- unos rođendanskog naloga: vrijeme, paket, broj djece, čarape, hrana, torte, dodatni slavljenici, dodatni animatori, dodatne opcije i napomene
- odabir jednog ili više animatora na nalogu
- spremanje naloga kao nacrta („U izradi”) ili za naplatu („Spreman za naplatu”)
- uređivanje naloga dok ga recepcija ne preuzme
- animator ne vidi cijene

**Recepcija**
- pregled aktivnih naloga sortiranih po vremenu završetka rođendana, odvojeno od naplaćenih
- otvaranjem naloga status se mijenja u „U naplati” i nalog se zaključava za animatora
- korekcija naplatnih stavki, unos pologa i popusta
- automatski izračun iznosa i prikaz stavki za Remaris (čarape, hrana, AM rođendan, torte, dodatne opcije)
- zaključivanje naloga tek nakon unosa broja Remaris računa (i kuhinjskog računa ako nalog sadrži hranu)

**Administrator**
- pregled korisnika te aktiviranje i deaktiviranje računa
- uređivanje cijena paketa i stavki cjenika – cijene se čitaju iz baze, ne iz koda

**Ostalo**
- automatsko osvježavanje stranica animatora i recepcije svakih 15 sekundi, koje se pauzira dok korisnik uređuje obrazac

## Poslovna pravila izračuna

```
osnovica            = cijena paketa + dodatna djeca + dodatni slavljenici + dodatni animatori
iznos nakon popusta = osnovica − osnovica × popust / 100
iznos nakon pologa  = iznos nakon popusta − polog
ukupno za naplatu   = iznos nakon pologa + torte + dodatne opcije

AM rođendan (Remaris) = ukupno za naplatu − čarape − hrana − torte − dodatne opcije
```

Zbroj svih stavki za Remaris uvijek odgovara konačnom iznosu za naplatu.

## Statusi naloga

`U izradi` → `Spreman za naplatu` → `U naplati` → `Naplaćeno`

## Tehnologije

- **ASP.NET Core Razor Pages** (C#)
- **Entity Framework Core** + **SQLite**
- HTML, CSS, JavaScript
- **GitHub Copilot** (Plan mode i Agent mode)
- Visual Studio Code, Git i GitHub

## Pokretanje

Potreban je instaliran [.NET SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/abarle23/zinx.git
cd zinx/zinXApp
dotnet run
```

Aplikacija se otvara na adresi prikazanoj u terminalu (lokalno, npr. `http://localhost:5046`). Pri prvom pokretanju baza se puni testnim korisnicima za sve tri uloge, paketima i cjenikom.

## Dokumentacija i testiranje

U sklopu završnog rada izrađeni su:
- specifikacija s **40 funkcionalnih i 13 nefunkcionalnih zahtjeva**
- UML dijagrami (slučajevi korištenja, aktivnosti, slijed, klase) i ERA model baze podataka
- **16 ručnih testnih scenarija** za sve tri uloge, uključujući statusni tijek naloga i provjeru da zbroj Remaris stavki odgovara iznosu za naplatu

## Razvoj uz GitHub Copilot

Aplikacija je razvijana uz GitHub Copilot, a svaki prijedlog je pregledan, ručno testiran i prilagođen stvarnim pravilima rada. Korišteni su različiti modeli ovisno o zadatku:

| Model | Za što je korišten |
|---|---|
| GPT-5.3-Codex (Auto) | plan implementacije, početno sučelje, prijava, vizualne dorade, administratorsko sučelje |
| Claude Sonnet 5 | podatkovni sloj, model prema ERA dijagramu, prijava preko baze, sučelja animatora i recepcije |
| GPT-5.6 Sol | kalkulator naplate i raspodjela stavki za Remaris |

Glavni zaključak: Copilot znatno ubrzava razvoj, ali ne poznaje poslovna pravila dok mu se precizno ne opišu, pa je ručna provjera i testiranje i dalje nužno – posebno kod kalkulatora naplate.

## Ograničenja prototipa

Nema integracije s Remarisom ni fiskalizacije, nema produkcijske autentifikacije, izvještaja ni statistike. Moguće nadogradnje: automatizirani testovi kalkulatora i statusnog tijeka, naprednija autentifikacija, izvještaji i produkcijska baza podataka.

## Autorica

**Anja Barle** – [abarle23@student.foi.hr](mailto:abarle23@student.foi.hr)
