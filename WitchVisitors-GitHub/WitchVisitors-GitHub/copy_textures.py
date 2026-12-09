# -*- coding: utf-8 -*-
import os
import shutil

src = r'E:\Workplace\MOD图像'
dst = r'E:\Workplace\WitchVisitors\Textures'
os.makedirs(dst, exist_ok=True)

pairs = {
    'femaleUpperHiro4x.png': '二阶堂希罗_4x立绘',
    'femaleUpperMilia4x.png': '佐伯米莉亚_4x立绘',
    'femaleUpperMelulu4x.png': '冰上梅露露_4x立绘',
    'femaleUpperNoa4x.png': '城崎诺亚_4x立绘',
    'femaleUpperAnan4x_v3.png': '夏目安安_4x立绘',
    'femaleUpperMargo4x.png': '宝生玛格_4x立绘',
    'femaleUpperYuki4x.png': '月代雪_4x立绘',
    'femaleUpperEmma4x.png': '樱羽艾玛_4x立绘',
    'femaleUpperShelly4x.png': '橘雪莉_4x立绘',
    'femaleUpperCoco4x.png': '泽渡可可_4x立绘',
    'femaleUpperAlisa4x.png': '紫藤亚里沙_4x立绘',
    'femaleUpperLeia4x.png': '莲见蕾雅_4x立绘',
    'femaleUpperHanna4x.png': '远野汉娜_4x立绘',
    'femaleUpperNano4x.png': '黑部奈叶香_4x立绘',
}

for name, folder in pairs.items():
    src_path = os.path.join(src, folder, name)
    out_name = 'femaleUpperAnan4x.png' if name.endswith('_v3.png') else name
    shutil.copyfile(src_path, os.path.join(dst, out_name))

print(len(os.listdir(dst)), 'files copied')
for f in sorted(os.listdir(dst)):
    print(f, os.path.getsize(os.path.join(dst, f)))
