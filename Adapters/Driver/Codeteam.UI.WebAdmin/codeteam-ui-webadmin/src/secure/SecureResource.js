import { getCookie, setCookie } from "../data/Cache"

const getUserResourceMenu = async () => {
    const resourceMenu = getCookie('resource-menu')  
    console.log("Cookie existente resourceMenu: ")
    console.log(resourceMenu)
    if(resourceMenu) return resourceMenu

    return await fetch('http://localhost:8080/user')
        .then((response) => response.json())
        .then((json) =>{
            // console.log('getUserResourceMenu: ')
            // console.log(json)
            console.log('Cookie criado ' + new Date())
            setCookie('resource-menu',json.resources,50)
            return json.resources
        });
}

export const getRoutesAuthFromUser = async () => {
    const resources  = await getUserResourceMenu()
    //console.log('getUserResourceMenu: ')
    //console.log(resources)
    if(!resources) return null
    return resources.map((resource,index)=>{
        return {
            path:resource.route
            ,element: resource.name
        }
    })
}

export default getUserResourceMenu