import fs from 'node:fs/promises';
import path from 'node:path';
import { json } from 'node:stream/consumers';

const root = process.cwd(); // current working directory
const destination = process.argv[2] //0: path to node.js executable - 1: path javascript file 2: first argumen : ...


if(!destination){
    console.error("Usage: deploy js <destination>");    
}else{
    const configPath = path.join(root,"tools/deploy-libraries/libraries.json");
    if(configPath){
        const config = JSON.parse(await fs.readFile(configPath,"utf-8"));
        if(config){
            for(const library of config.libraries){
                for(const file of library.files){
                    let fns = file.source.split("/").at(-1);
                    const source = path.join(root,'node_modules',library.package,file.source);                    
                    if(source){
                        const full_destination = destination + '/' + fns;
                        const target = path.join(root,full_destination);
                        console.log(source);
                        console.log(target);
                        await fs.mkdir(path.dirname(target), {recursive: true});
                        await fs.copyFile(source,target);
                    }
                }
            }
        }
    }
}

