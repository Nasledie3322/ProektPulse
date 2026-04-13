const fs = require('fs');

const data = [];

// --- Warehouse 1: Электроника (Основной склад) ---
const techImages = {
    "Телефон": ["https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=600&q=80", "https://images.unsplash.com/photo-1598327105666-5b89351cb31b?w=600&q=80", "https://images.unsplash.com/photo-1536844962263-652f995a947c?w=600&q=80"],
    "Ноутбук": ["https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=600&q=80", "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=600&q=80"],
    "Планшет": ["https://images.unsplash.com/photo-1585790050230-5dd28404ccb9?w=600&q=80", "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=600&q=80"],
    "Часы": ["https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=600&q=80", "https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=600&q=80"]
};
const techBrands = ["Apple", "Samsung", "Google", "Xiaomi", "Asus", "Dell", "HP"];

for (let i=0; i<30; i++) {
    const subs = Object.keys(techImages);
    const sub = subs[Math.floor(Math.random()*subs.length)];
    const brand = techBrands[Math.floor(Math.random()*techBrands.length)];
    const name = `${sub} ${brand} X${Math.floor(Math.random()*90)+10}`;
    data.push({
        Name: name, Description: `Современный инновационный ${sub.toLowerCase()} от мирового бренда ${brand}.`,
        Price: Math.floor(Math.random()*1500) + 200, ImageUrl: techImages[sub][Math.floor(Math.random()*techImages[sub].length)],
        TargetWarehouse: "Основной склад"
    });
}

// --- Warehouse 2: Бытовая техника (Склад Душанбе) ---
const homeImages = {
    "Телевизор": ["https://images.unsplash.com/photo-1593359677879-a4bb92f829d1?w=600&q=80", "https://images.unsplash.com/photo-1593784991095-a205069470b6?w=600&q=80"],
    "Холодильник": ["https://images.unsplash.com/photo-1584568694244-14fbdf83bd30?w=600&q=80"],
    "Стиральная машина": ["https://images.unsplash.com/photo-1626806819282-2c1dc01a5e0c?w=600&q=80"],
    "Кофемашина": ["https://images.unsplash.com/photo-1495474472205-51f7bbac8f65?w=600&q=80"]
};
const homeBrands = ["LG", "Bosch", "Samsung", "Philips", "DeLonghi"];
for (let i=0; i<30; i++) {
    const subs = Object.keys(homeImages);
    const sub = subs[Math.floor(Math.random()*subs.length)];
    const brand = homeBrands[Math.floor(Math.random()*homeBrands.length)];
    const name = `${sub} ${brand} Model ${Math.floor(Math.random()*9)}00`;
    data.push({
        Name: name, Description: `Надежная бытовая техника для вашего дома. Энергоэффективность и стиль.`,
        Price: Math.floor(Math.random()*1000) + 100, ImageUrl: homeImages[sub][Math.floor(Math.random()*homeImages[sub].length)],
        TargetWarehouse: "Склад Душанбе"
    });
}

// --- Warehouse 3: Аудио и Периферия (Склад Кулоб) ---
const audioImages = {
    "Наушники": ["https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=600&q=80"],
    "Микрофон": ["https://images.unsplash.com/photo-1520523839897-bd0b52f945a0?w=600&q=80"],
    "Колонка": ["https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=600&q=80"],
    "Геймпад": ["https://images.unsplash.com/photo-1592840496694-26d035b52b48?w=600&q=80"],
    "Клавиатура": ["https://images.unsplash.com/photo-1595225476474-87563907a212?w=600&q=80"]
};
const audioBrands = ["Sony", "Logitech", "Razer", "JBL", "HyperX"];
for (let i=0; i<30; i++) {
    const subs = Object.keys(audioImages);
    const sub = subs[Math.floor(Math.random()*subs.length)];
    const brand = audioBrands[Math.floor(Math.random()*audioBrands.length)];
    const name = `${sub} ${brand} Pro ${Math.floor(Math.random()*5)+1}`;
    data.push({
        Name: name, Description: `Профессиональная периферия для работы и игр.`,
        Price: Math.floor(Math.random()*200) + 50, ImageUrl: audioImages[sub][Math.floor(Math.random()*audioImages[sub].length)],
        TargetWarehouse: "Склад Кулоб"
    });
}

// --- Warehouse 4: Одежда и Обувь (Склад Худжанд) ---
const clothesImages = {
    "Кроссовки": ["https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=600&q=80", "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=600&q=80"],
    "Куртка": ["https://images.unsplash.com/photo-1591047139829-d91aecb6caea?w=600&q=80", "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=600&q=80"],
    "Футболка": ["https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600&q=80"]
};
const clothesBrands = ["Nike", "Adidas", "Puma", "Zara", "H&M"];
for (let i=0; i<30; i++) {
    const subs = Object.keys(clothesImages);
    const sub = subs[Math.floor(Math.random()*subs.length)];
    const brand = clothesBrands[Math.floor(Math.random()*clothesBrands.length)];
    const name = `${sub} ${brand} ${["Sport", "Casual", "Classic", "Urban"][Math.floor(Math.random()*4)]}`;
    data.push({
        Name: name, Description: `Стильная и очень удобная одежда из премиальных материалов.`,
        Price: Math.floor(Math.random()*150) + 20, ImageUrl: clothesImages[sub][Math.floor(Math.random()*clothesImages[sub].length)],
        TargetWarehouse: "Склад Худжанд"
    });
}

// Ensure unique IDs per item
const uniqueData = data.map((d, i) => {
    // Avoid strictly identical names
    d.Name = `${d.Name} #${i+100}`;
    return d;
});

const outDir = 'c:\\Users\\user\\Desktop\\PulseProekt\\PulseInventoryApi\\Data';
if (!fs.existsSync(outDir)) fs.mkdirSync(outDir, { recursive: true });

fs.writeFileSync(`${outDir}\\products.json`, JSON.stringify(uniqueData, null, 2));
console.log('Successfully wrote products.json!');
