# WeatherApp – uporabniška navodila

Če aplikacija še ne deluje, sledite [navodilom za Docker](../README.md#start-the-app-and-postgresql).

## Prijava

1. Odprite [WeatherApp](http://127.0.0.1:8080).
2. Vnesite uporabniško ime in geslo. Uporabite vsaj šest znakov, veliko in malo črko, številko ter poseben znak.
3. Za nov račun izberite **Register**. Če račun že imate, izberite **Sign in**.

![Prijava in registracija](login.png)

## Napoved in kakovost zraka

V polje **Latitude** vnesite zemljepisno širino od −90 do 90. V polje **Longitude** vnesite dolžino od −180 do 180.
Za prvi preizkus lahko ohranite privzeti vrednosti.

- **Show forecast** prikaže trenutno vreme in dnevno napoved za izbrano lokacijo.
- Za urno napoved izberite kartico dneva. Za vrnitev izberite **Back to daily forecast**.
- **Show air quality** prikaže evropski indeks kakovosti zraka.

Za sveže podatke potrebujete internetno povezavo. Če podatkov ni, preverite koordinati in poskusite znova.

## Priljubljene lokacije

1. Vnesite koordinati. Če želite, v **Favorite name (optional)** vnesite ime, na primer *Dom*.
2. Izberite **Save favorite**. Lokacija se prikaže pod **Favorites**.
3. Za ogled napovedi izberite shranjeno lokacijo.
4. Za preimenovanje izberite lokacijo, spremenite ime in izberite **Save favorite**. Koordinati pustite nespremenjeni.
5. Za izbris izberite **Remove** ob lokaciji. Aplikacija jo takoj odstrani.

![Vremenska stran s shranjeno lokacijo](weather.png)

Za odjavo izberite **Home** in nato **Sign out**. Po ponovni prijavi bodo vaše lokacije še vedno na voljo.

## Statistika za skrbnika

Če imate vlogo **Administrator**, izberite **Admin**. Stran prikazuje število računov, dnevne podatke po času UTC in najpogosteje iskana območja.
Vsak aktiven račun šteje enkrat na dan. Vsaka uspešna poizvedba šteje posebej.

![Pregled statistike v preizkusnem okolju](admin.png)
