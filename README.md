# Ventilátor s web serverem řízený ESP32

Ventilátor v nastavovacím módu emituje vlastní Wifi Access Point a web server dostupný na konstantní IP adrese.

## Účel projektu

V jedné místnosti mám málo provětrávaný roh, kde se sráží vlhkost. Cílem bylo vyrobit kompaktní ventilátor s nastavovatelným během.

## Požadavky na software

[Nanoframework](https://nanoframework.net/)

## Požadavky na harware

- ESP32 s Wifi
- [Tělo](./Docs/Vetracek_telo.stl) a [víko](./Docs/Vetracek_vyko.stl)
- Elektro součástky dle [schéma](./Docs/Ventilator-ESP32.drawio.png)
- Vstupní zdroj 12V 3,5 Jack

## Výrobek

- [Čelní strana](./Docs/Vetrak_celo.jpg)
- [Zadní strana](./Docs/Vetrak_zadni_cast.jpg)

### Nasazení projektu na vaše zařízení

- Nastudujte si jak zprovoznit nanoframework [Getting Started](https://docs.nanoframework.net/content/getting-started-guides/getting-started-managed.html)


## Spustit příklad

### První start

- není li nastavené připojení k Wifi nastartuje se Web server a Access Point
- připojte se k Wifi `Rosdata-Ventilator`
- dp prohlížeče zadejte url `http://192.168.4.1`
- [Video](https://jottacloud.com/s/161bb6a23cd9eed47c69345b2ddface19bf) 

### Nastavovací mód

- Je-li na GPIO 4 vstup High na 5s, spustí se AP Wifi, pak stejný postup jako `První start`

