import * as React from 'react'
import { styled } from '@mui/material/styles'
import MuiDrawer from '@mui/material/Drawer'
import List from '@mui/material/List'
import Typography from '@mui/material/Typography'
import Divider from '@mui/material/Divider'
import IconButton from '@mui/material/IconButton'
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft'
import ChevronRightIcon from '@mui/icons-material/ChevronRight'
import ListItem from '@mui/material/ListItem'
import ListItemButton from '@mui/material/ListItemButton'
import ListItemIcon from '@mui/material/ListItemIcon'
import ListItemText from '@mui/material/ListItemText'
import InboxIcon from '@mui/icons-material/MoveToInbox'
import MailIcon from '@mui/icons-material/Mail'
import WorkOutlineIcon from '@mui/icons-material/WorkOutline'
import LabelIcon from '@mui/icons-material/Label'
import KeyboardDoubleArrowRightIcon from '@mui/icons-material/KeyboardDoubleArrowRight'
import AccountBoxIcon from '@mui/icons-material/AccountBox'
import HomeIcon from '@mui/icons-material/Home'
import LiveHelpIcon from '@mui/icons-material/LiveHelp'
import SettingsSystemDaydreamIcon from '@mui/icons-material/SettingsSystemDaydream'
import CorporateFareIcon from '@mui/icons-material/CorporateFare'
import StorefrontIcon from '@mui/icons-material/Storefront'
import LocalOfferIcon from '@mui/icons-material/LocalOffer'

var icons = {
   home: HomeIcon
  ,help: LiveHelpIcon
  ,inbox: InboxIcon
  ,mail: MailIcon
  ,label: LabelIcon
  ,workOutline: WorkOutlineIcon
  ,accountBox: AccountBoxIcon
  ,keybouardDoubleArrow: KeyboardDoubleArrowRightIcon
  ,tenant:SettingsSystemDaydreamIcon
  ,corpCustomer: CorporateFareIcon
  ,business: StorefrontIcon
  ,offerCatalog: LocalOfferIcon
}

const drawerWidth = 240

const openedMixin = (theme) => ({
  width: drawerWidth,
  transition: theme.transitions.create('width', {
    easing: theme.transitions.easing.sharp,
    duration: theme.transitions.duration.enteringScreen,
  }),
  overflowX: 'hidden',
})

const closedMixin = (theme) => ({
  transition: theme.transitions.create('width', {
    easing: theme.transitions.easing.sharp,
    duration: theme.transitions.duration.leavingScreen,
  }),
  overflowX: 'hidden',
  width: `calc(${theme.spacing(7)} + 1px)`,
  [theme.breakpoints.up('sm')]: {
    width: `calc(${theme.spacing(8)} + 1px)`,
  },
})


const DrawerHeader = styled('div')(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'flex-end',
  padding: theme.spacing(0, 1),
  // necessary for content to be below app bar
  ...theme.mixins.toolbar,
}))

const Drawer = styled(MuiDrawer, { shouldForwardProp: (prop) => prop !== 'open' })(
  ({ theme, open }) => ({
    width: drawerWidth,
    flexShrink: 0,
    whiteSpace: 'nowrap',
    boxSizing: 'border-box',
    ...(open && {
      ...openedMixin(theme),
      '& .MuiDrawer-paper': openedMixin(theme),
    }),
    ...(!open && {
      ...closedMixin(theme),
      '& .MuiDrawer-paper': closedMixin(theme),
    }),
  }),
)

const buildMenu = (menuItens,open) => {
  let menu = menuItens.map((item,index) =>{
  
    var Icon = icons[item.icon] || icons['accountBox']
   
    return(<ListItem  key={item.label} disablePadding sx={{ display: 'block' }}>
      <ListItemButton
        href={item.route||'/'}
        sx={{
          minHeight: 48,
          justifyContent: open ? 'initial' : 'center',
          px: 2.5,
        }}
      >
        <ListItemIcon
          sx={{
            minWidth: 0,
            mr: open ? 3 : 'auto',
            justifyContent: 'center',
          }}
        >
          <Icon/>
        </ListItemIcon>
        <ListItemText primary={item.label} sx={{ opacity: open ? 1 : 0 }} />
      </ListItemButton>
    </ListItem>)
      })
  return(<List>{menu}</List>)
}

const MenuLeft = ({ open ,theme, handleDrawerClose, systemName1, systemName2, menuItens }) => {

  const Menu = buildMenu(menuItens||[],open)
  
  return(
    <Drawer variant="permanent" open={open}>
          <DrawerHeader>
            <Typography variant="h6" 
              sx={ {
                flexGrow: 1
              }}>
                <strong>{ systemName1||'WITE'}</strong>{ systemName2||'LABEL'}
            </Typography>
            <IconButton onClick={handleDrawerClose}>
              {theme.direction === 'rtl' ? <ChevronRightIcon /> : <ChevronLeftIcon />}
            </IconButton>

          </DrawerHeader>
          <Divider />
          {Menu}
        </Drawer> 
  )
}

export default MenuLeft