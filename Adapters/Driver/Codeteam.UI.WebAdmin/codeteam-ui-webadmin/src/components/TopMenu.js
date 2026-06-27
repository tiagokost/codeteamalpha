import React from 'react'
import { Toolbar, IconButton, Typography } from '@mui/material'
import MenuIcon from '@mui/icons-material/Menu'
import AccountMenu from '../components/AccountMenu'
import LabelEnv from '../components/LabelEnv'
import MuiAppBar from '@mui/material/AppBar'
import { styled } from '@mui/material/styles'

const drawerWidth = 240

const AppBar = styled(MuiAppBar, {
  shouldForwardProp: (prop) => prop !== 'open',
})(({ theme, open }) => ({
  zIndex: theme.zIndex.drawer + 1,
  transition: theme.transitions.create(['width', 'margin'], {
    easing: theme.transitions.easing.sharp,
    duration: theme.transitions.duration.leavingScreen,
  }),
  ...(open && {
    marginLeft: drawerWidth,
    width: `calc(100% - ${drawerWidth}px)`,
    transition: theme.transitions.create(['width', 'margin'], {
      easing: theme.transitions.easing.sharp,
      duration: theme.transitions.duration.enteringScreen,
    }),
  }),
}))

const TopMenu = ( props ) => {
  //console.log('TopMenu' + props.open)
  return (
    <AppBar position="fixed" open={props.open}>
    <Toolbar>
      <IconButton
        color="inherit"
        aria-label="open drawer"
        onClick={props.handleDrawerOpen}
        edge="start"
        sx={{
          marginRight: 5,
          ...(props.open && { display: 'none' }),
        }}>
        <MenuIcon />
        
      </IconButton>
      <Typography variant="h6" 
        sx={ {
          flexGrow: 1
        }}>
          <LabelEnv env={props.env}/>
      </Typography>

      <AccountMenu/>
    </Toolbar>
    </AppBar>
  )
}

export default TopMenu