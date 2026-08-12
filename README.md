# LCM Web API — Task #3

## 1. Mahalliy tekshirish (o'z kompyuteringda)

```bash
dotnet run
```

Boshqa terminalda:

```bash
curl "http://localhost:8080/bunyodmusaev007_email_com?x=4&y=6"
# natija: 12

curl "http://localhost:8080/bunyodmusaev007_email_com?x=abc&y=6"
# natija: NaN
```

Agar hammasi ishlasa — Internetga chiqarish (deploy) vaqti keldi.

## 2. Internetga chiqarish — Render.com orqali (bepul, eng oddiy yo'l)

1. GitHub'da yangi repository och va shu 3 faylni (`Program.cs`, `LcmApi.csproj`, `Dockerfile`) yukla.
2. https://render.com saytiga kirib, GitHub bilan ro'yxatdan o't.
3. **New +** → **Web Service** ni bos.
4. O'sha GitHub repository'ni tanla.
5. **Environment**: "Docker" ni tanla (Render Dockerfile'ni avtomatik topadi).
6. **Instance Type**: Free ni tanla.
7. **Create Web Service** ni bos — build va deploy 2-5 daqiqa vaqt oladi.
8. Deploy tugagach, senga shunday manzil beriladi:
   `https://SENING-NOMING.onrender.com`
9. Tekshir:
   `https://SENING-NOMING.onrender.com/bunyodmusaev007_email_com?x=4&y=6`
   Brauzerda ochib ko'r — faqat `12` chiqishi kerak (hech qanday HTML emas).

⚠️ MUHIM: Render'ning bepul tarifida server 15 daqiqa foydalanilmasa "uxlab qoladi" va birinchi so'rov 30-50 soniya kutadi. Shuning uchun task ham aytgan: **"wake up your server before submission"** — javob yuborishdan oldin manzilni brauzerda bir marta ochib, "uyg'ot".

## 3. Muqobil variantlar

- **Fly.io** — shuningdek Dockerfile'ni to'g'ridan-to'g'ri ishlatadi, `fly launch` va `fly deploy` buyruqlari bilan.
- **Railway.app** — GitHub repo'ni ulash orqali, Render'ga o'xshash.

## 4. Topshirish

`🤖submit-1-2-3` kanaliga:

```
!task3 bunyodmusaev007@email.com https://SENING-NOMING.onrender.com/bunyodmusaev007_email_com?x={}&y={}
```

(`{}` belgilarini xuddi shunday, o'zgartirmasdan qoldirish kerak — bu shablon belgisi.)
