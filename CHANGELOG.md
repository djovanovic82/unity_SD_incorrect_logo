# Changelog

## 2026-12-25 — SmartData brend
- Pravi SmartData logo i šest grešaka.
- Potpuno beo logo, tamna podloga, tamnocrvena i roze sa loga; igrači roze i beli, bez plave i narandžaste.
- Odbrojavanje: tamnocrven kvadrat, beo broj.
- Scena: `Assets/Scenes/Main_SmartData.unity`.

## 2026-12-24 — Tempo odbrojavanja kao u ostalim igrama
- Broj po sekundu, pa „KRENI!/GO!“ 0,6 s. Broj je trajao 0,7 s.
- Izgled je i dalje sopstveni crtež igre, ne zajednički kvadrat.

## 2026-12-24 — Coca-Cola: engleski, čitljiv rezultat igrača 2
- Ime i rezultat igrača 2 su zlatni (u hubu su bili crni na tamnoj traci). Dugmad oba igrača ostaju bela (`buttonsUsePlayerColor`).
- Coca-Cola tema je na engleskom: tema nosi svoj jezik (`ThemePreset.language`), prevedeni i opisi grešaka.

## 2026-12-11 — Camel brend po principu Heineken/Wargaming
- Novi Camel logo (plavi natpis, žuta kamila) sa mekom senkom — isti logo svuda, GUID-ovi slika nepromenjeni.
- Jedna žuta pustinja kao pozadina na svim ekranima (početni/rezultat i igra, landscape i portrait).
- Dugmad u plavoj sa loga (#004472), natpis žut kao kamila sa loga (#EEBD4E); odbrojavanje plavo.
- Igrači: igrač 1 plavi, igrač 2 žuti (ime ŽUTI umesto NARANDŽASTI). Teren/podloga gde je bila žuta → boja senke kamile (#C06038), da se žuti igrač vidi.

## Standard v2.0 — logo u zoni svakog igrača — 2026-11-28
- Logo brenda u zoni svakog igrača, okrenut ka njemu: tokom igre (vodeni žig u polju igrača, ne smeta igri) i na ekranu rezultata. Providnost / uključivanje u brend profilu (Inspector).

## Standard v2.0 (tura 2) — 2026-11-28
- SmartData Core 2.3.0 ugrađen u `Packages/com.smartdata.core`: zastor bez poskoka pri pokretanju (profil ekrana se pamti).
- „SPREMAN!“ → „SPREMAN“ („READY!“ → „READY“).

## Unreleased — App icon

- `VERSION` renamed to `VERSION.txt`: on macOS a root file named `VERSION` is picked up by the Android NDK as the C++ `<version>` header and breaks the IL2CPP build.
- New SmartData app icon (`Art/Icon/AppIcon.png`, 1024 px): diagonal split, SmartData mark on white top-left, game motif bottom-right, magenta seam. Set as the Default Icon for all platforms (ProjectSettings + build tools).
- Generator and logo in `Tools~/icon/` (`python3 Tools~/icon/make_icon.py Tools~/icon/smartdata_mark.png`).

## 1.3.0 — 2026-10-21
- Dizajn teme (ThemePreset): Camel, Coca-Cola, Heineken – boje, pozadina (Cover, radi za landscape i portrait), polja, dugmad, naslovi SR/EN i sopstvena baza logoa.
- Po brendu 6 rundi sa različitim greškama (boja, ogledalo, nagib, spljošten, deo koji nedostaje, brend-specifična greška).
- LAYOUT → tileAspect: pravougaona polja za široke logoe (tema ga postavlja sama).
- Inspector → TEME: primena teme jednim klikom; "Kreiraj / dopuni brend teme" pravi assete iz Assets/Art/Brands (postojeće ne prepisuje).
- Admin → TEMA: promena teme na licu mesta; u buildu se pamti posle restarta.
- Raspored mreže izbegava nepotpun poslednji red kad god je razlika u veličini polja mala.

## 1.2.0 — 2026-10-05
- ISPRAVKA (glavni uzrok "klik ne radi"): providna Attract TapArea nije primala klikove jer je u Unity 2022
  "Cull Transparent Mesh" podrazumevano uključen. Sada se isključuje u runtime-u (radi i na postojećoj sceni) i u Setup/Repair.
- ISPRAVKA: EventSystem uvek dobija input modul koji odgovara aktivnom Input backend-u (Old / Both / New Input System).
- ISPRAVKA: CanvasGroup se postavlja pre aktivacije ekrana (Selectable-i odmah vide ispravno interactable stanje).
- Start ekran: SPREMAN postaje zelen, protivnik vidi "Protivnik je spreman!"; dugme se više ne sivi.
- DEBUG → editorSinglePlayerStart (podrazumevano uključeno): u Editoru jedan pritisak pokreće meč. Build se ne menja.
- DEBUG → logInput: loguje svaki klik/dodir i razlog odbijanja.
- FLOW SELF-TEST (Play Mode, dugme u Inspectoru): automatski prolazi ceo tok i raycast-om proverava da li išta blokira dugmad i polja.
- Validator: provera input modula, TapArea i Input System podešavanja.

## 1.1.0 — 2026-10-05
- Novo: `LAYOUT → splitDirection` (AlongLongSide / AlongShortSide / Auto) – podela ekrana prema dužoj ili kraćoj ivici, nezavisno od orijentacije (landscape i portrait).
- Isto podešavanje po profilu (`DisplayProfile → splitDirection`) uz override.
- Novo: `DisplayProfile → overrideRotations` – ručne rotacije zona se primenjuju samo kada je uključeno (inače se računaju automatski).
- Brzi izbor "Igrači" i "Podela ekrana" na vrhu Inspectora.
- Auto ponašanje je isto kao u 1.0.0.

## 1.0.0 — 2026-10-05
- Prva verzija igre "Pronađi pogrešan logo" (1 na 1, touch).
- Inspector-first konfiguracija (PROJECT … DEBUG), Edit Mode preview svih ekrana.
- Display profili: Full HD Landscape 1920×1080, Full HD Portrait 1080×1920, 1920×1200, iPad 2048×1536, 2880×1800, 1200×1920.
- Režimi: horizontalni sto (igrači naspram) i uspravan ekran (igrači jedan pored drugog).
- Auto raspored mreže (npr. 4×4 → 8×2 u širokoj zoni), HUD gore ili sa strane.
- Dodir na pointer-down, anti-spam po igraču, suzbijanje sintetičkog miša, centralni input lock.
- Kazna zamrzavanjem (opciono rastuća), tajmer runde, otkrivanje lažnog logoa i opis greške.
- Lokalna statistika (JSON), CSV izvoz, skriveni admin, kiosk podešavanja.
- Setup / Repair (preserve data), Validator, Build (Windows x64, Android ARM64, iPad), Game View preseti.
- Demo logoi (7 parova) generisani pri Setup-u.
