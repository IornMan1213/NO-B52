#!/usr/bin/env python3
"""Download the free (CC-BY) Sketchfab weapon models the B-52 uses into ~/Downloads/NO-B52-models (WP8).

    python3 tools/fetch_weapon_models.py            asks for your Sketchfab API token
    SKETCHFAB_TOKEN=... python3 tools/fetch_weapon_models.py
    python3 tools/fetch_weapon_models.py --open     no token: opens each model's page so you can click Download

The token is on https://sketchfab.com/settings/password ("API token"). It is only sent to api.sketchfab.com and is
not saved. Each model is saved as <code>.zip (the glTF download) beside a CREDITS.txt listing author and licence:
CC-BY needs that credit in the README.
"""
import getpass, json, os, sys, urllib.request, webbrowser

# code: (Sketchfab uid, what it is)
MODELS = {
    'GBU31':   ('8dedf70020a540558b75e21eb78870dd', 'GBU-31 JDAM Bomb - Low Poly, Textured'),
    'GBU12':   ('c7451f92b15345819c566f4a5080bccc', 'GBU-12 Paveway II Laser-Guided Bomb'),
    'AGM86B':  ('de64a3d9282249e39760a5fee425e7ae', 'AGM-86'),
    'AGM154':  ('03148c5054e54a1c99980aff68952c0f', 'AGM-154 JSOW missile'),
    'AGM158A': ('1b1f0f509249401297057ee97b511ee0', 'Agm-158 - wings extended'),
}
OUT = os.path.expanduser('~/Downloads/NO-B52-models')
API = 'https://api.sketchfab.com/v3/models/'
UA = {'User-Agent': 'NO-B52 model fetch'}


def get_json(url, token=None):
    h = dict(UA)
    if token: h['Authorization'] = 'Token ' + token
    with urllib.request.urlopen(urllib.request.Request(url, headers=h), timeout=60) as r:
        return json.load(r)


def main():
    os.makedirs(OUT, exist_ok=True)
    credits = []
    for code, (uid, title) in MODELS.items():
        m = get_json(API + uid)
        lic = (m.get('license') or {}).get('label', '?')
        credits.append(f"{code}: \"{m['name']}\" by {m['user']['displayName']} ({m['user']['profileUrl']}), {lic}, {m['viewerUrl']}")
    with open(os.path.join(OUT, 'CREDITS.txt'), 'w') as f: f.write('\n'.join(credits) + '\n')
    print('\n'.join(credits))

    if '--open' in sys.argv:
        for code, (uid, _) in MODELS.items(): webbrowser.open(f'https://sketchfab.com/3d-models/{uid}#download')
        print(f'\nOpened {len(MODELS)} pages. Download each as glTF into {OUT}, named <code>.zip ({", ".join(MODELS)}).')
        return

    token = os.environ.get('SKETCHFAB_TOKEN') or getpass.getpass('Sketchfab API token (settings > Password & API): ').strip()
    for code, (uid, title) in MODELS.items():
        dest = os.path.join(OUT, code + '.zip')
        if os.path.exists(dest): print(f'{code}: already there'); continue
        try:
            d = get_json(API + uid + '/download', token)
        except urllib.error.HTTPError as e:
            print(f'{code}: download refused ({e.code}{": bad or missing token" if e.code in (401, 403) else ""})'); continue
        g = d.get('gltf') or d.get('glb') or d.get('source')
        if not g: print(f'{code}: no download offered ({list(d)})'); continue
        print(f'{code}: {title}, {g.get("size", 0) / 1e6:.1f} MB ...', end=' ', flush=True)
        urllib.request.urlretrieve(g['url'], dest)            # a signed URL: no token needed
        print('saved', dest)
    print(f'\nDone: {OUT}. Tell Claude when they are there.')


if __name__ == '__main__':
    main()
