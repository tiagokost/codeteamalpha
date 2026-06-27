import * as React from 'react'
import { styled, useTheme } from '@mui/material/styles'
import Box from '@mui/material/Box'
import MenuLeft from '../components/MenuLeft'
import TopMenu from '../components/TopMenu'
import CssBaseline from '@mui/material/CssBaseline'
import { setCookie } from '../data/Cache'

const DrawerHeader = styled('div')(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'flex-end',
  padding: theme.spacing(0, 1),
  // necessary for content to be below app bar
  ...theme.mixins.toolbar,
}))

const Template = ( props ) => {
  const theme = useTheme()
  console.log('menu: ')
  console.log(props.menu)

  const handleDrawerOpen = () => {
    setCookie('menu-open',true,100000)
    props.setOpen(true)
    //console.log("Gravou cookie true")
  };

  const handleDrawerClose = () => {
    setCookie('menu-open',false,100000)
    props.setOpen(false)
    //console.log("Gravou cookie false")

  }

  return (
      <Box  sx={{ display: 'flex' }}>
        <CssBaseline />
        <TopMenu 
          handleDrawerOpen={handleDrawerOpen}
          {...props}
          />
        <MenuLeft
          menuItens={props.menu}
        
          handleDrawerClose={handleDrawerClose}
          systemName1={props.systemName1}
          systemName2={props.systemName2}
          theme={theme}
          {...props}
          >
        </MenuLeft>
        
        <Box component="main" sx={{ flexGrow: 1, p: 3 }}>
          <DrawerHeader />
          {/* CONTENT */}
          {props.children} 
        </Box>     
      </Box>   
  )
}

export default Template

